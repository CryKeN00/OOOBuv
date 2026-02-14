using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OOOBuv.Models;
using OOOBuv;

namespace OOOBuv
{
    public partial class MyOrdersForm : Form
    {
        private List<Order> myOrders = new List<Order>();
        private DataTable ordersTable;
        private string currentClientName => LoginForm.CurrentUser?.FullName ?? "";

        public MyOrdersForm()
        {
            InitializeComponent();
            LoadMyOrders();
            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            dgvMyOrders.AutoGenerateColumns = false;
            dgvMyOrders.Columns.Clear();

            // Колонка с номером заказа
            DataGridViewTextBoxColumn colOrderNumber = new DataGridViewTextBoxColumn
            {
                HeaderText = "№ заказа",
                DataPropertyName = "OrderNumber", // Это должно соответствовать имени в DataTable
                Width = 80,
                Name = "OrderNumber",
                ReadOnly = true
            };
            dgvMyOrders.Columns.Add(colOrderNumber);

            // Колонка с датой заказа
            DataGridViewTextBoxColumn colOrderDate = new DataGridViewTextBoxColumn
            {
                HeaderText = "Дата заказа",
                DataPropertyName = "OrderDate",
                Width = 100,
                Name = "OrderDate",
                ReadOnly = true
            };
            dgvMyOrders.Columns.Add(colOrderDate);

            // Колонка с датой доставки
            DataGridViewTextBoxColumn colDeliveryDate = new DataGridViewTextBoxColumn
            {
                HeaderText = "Дата доставки",
                DataPropertyName = "DeliveryDate",
                Width = 100,
                Name = "DeliveryDate",
                ReadOnly = true
            };
            dgvMyOrders.Columns.Add(colDeliveryDate);

            // Колонка со статусом
            DataGridViewTextBoxColumn colStatus = new DataGridViewTextBoxColumn
            {
                HeaderText = "Статус",
                DataPropertyName = "Status",
                Width = 100,
                Name = "Status",
                ReadOnly = true
            };
            dgvMyOrders.Columns.Add(colStatus);

            // Колонка с суммой
            DataGridViewTextBoxColumn colTotalPrice = new DataGridViewTextBoxColumn
            {
                HeaderText = "Сумма",
                DataPropertyName = "TotalPrice",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" },
                Name = "TotalPrice",
                ReadOnly = true
            };
            dgvMyOrders.Columns.Add(colTotalPrice);

            // Колонка с кнопкой "Детали"
            DataGridViewButtonColumn colDetails = new DataGridViewButtonColumn
            {
                HeaderText = "Детали",
                Text = "👁️ Просмотр",
                UseColumnTextForButtonValue = true,
                Width = 80,
                Name = "DetailsButton"
            };
            colDetails.DefaultCellStyle.BackColor = Color.FromArgb(155, 89, 182);
            colDetails.DefaultCellStyle.ForeColor = Color.White;
            colDetails.FlatStyle = FlatStyle.Flat;
            dgvMyOrders.Columns.Add(colDetails);

            // Настройка внешнего вида
            dgvMyOrders.EnableHeadersVisualStyles = false;
            dgvMyOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(155, 89, 182);
            dgvMyOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMyOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvMyOrders.ColumnHeadersHeight = 40;
            dgvMyOrders.RowTemplate.Height = 35;
            dgvMyOrders.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(236, 240, 241);
            dgvMyOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyOrders.CellClick += DgvMyOrders_CellClick;

            // Добавляем форматирование строк после загрузки данных
            dgvMyOrders.DataBindingComplete += DgvMyOrders_DataBindingComplete;
        }

        private void DgvMyOrders_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Форматируем строки в зависимости от статуса
            foreach (DataGridViewRow row in dgvMyOrders.Rows)
            {
                if (row.Cells["Status"].Value != null)
                {
                    string status = row.Cells["Status"].Value.ToString();
                    if (status == "Новый")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 200);
                        row.DefaultCellStyle.ForeColor = Color.Black;
                    }
                    else if (status == "Завершен")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(200, 255, 200);
                        row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                    }
                }
            }
        }

        private void LoadMyOrders()
        {
            myOrders.Clear();

            // Создаем DataTable с правильными именами колонок
            ordersTable = new DataTable();
            ordersTable.Columns.Add("OrderNumber", typeof(string));
            ordersTable.Columns.Add("OrderDate", typeof(string));
            ordersTable.Columns.Add("DeliveryDate", typeof(string));
            ordersTable.Columns.Add("Status", typeof(string));
            ordersTable.Columns.Add("TotalPrice", typeof(decimal));

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Orders WHERE ClientFullName = @client ORDER BY OrderDate DESC";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@client", currentClientName);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var order = new Order
                            {
                                Id = reader.GetInt32(0),
                                OrderNumber = reader.GetString(1),
                                OrderDate = DateTime.Parse(reader.GetString(2)),
                                DeliveryDate = DateTime.Parse(reader.GetString(3)),
                                PickupPoint = reader.GetString(4),
                                ClientFullName = reader.GetString(5),
                                PickupCode = reader.GetString(6),
                                Status = reader.GetString(7)
                            };

                            // Загружаем детали и считаем сумму
                            LoadOrderDetails(order, connection);
                            myOrders.Add(order);

                            // Добавляем строку в DataTable
                            DataRow row = ordersTable.NewRow();
                            row["OrderNumber"] = order.OrderNumber;
                            row["OrderDate"] = order.OrderDate.ToString("dd.MM.yyyy");
                            row["DeliveryDate"] = order.DeliveryDate.ToString("dd.MM.yyyy");
                            row["Status"] = order.Status;
                            row["TotalPrice"] = order.TotalPrice;

                            ordersTable.Rows.Add(row);
                        }
                    }
                }
            }

            dgvMyOrders.DataSource = ordersTable;
            UpdateStatusBar();
        }

        private void LoadOrderDetails(Order order, SQLiteConnection connection)
        {
            string query = "SELECT * FROM OrderDetails WHERE OrderId = @orderId";
            using (var cmd = new SQLiteCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@orderId", order.Id);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var detail = new OrderDetail
                        {
                            Id = reader.GetInt32(0),
                            OrderId = reader.GetInt32(1),
                            ProductArticle = reader.GetString(2),
                            Quantity = reader.GetInt32(3)
                        };

                        // Загружаем информацию о товаре
                        string productQuery = "SELECT * FROM Products WHERE Article = @article";
                        using (var productCmd = new SQLiteCommand(productQuery, connection))
                        {
                            productCmd.Parameters.AddWithValue("@article", detail.ProductArticle);
                            using (var productReader = productCmd.ExecuteReader())
                            {
                                if (productReader.Read())
                                {
                                    detail.Product = new Product
                                    {
                                        Name = productReader.GetString(2),
                                        Price = productReader.GetDecimal(4),
                                        Discount = productReader.GetInt32(8)
                                    };
                                }
                            }
                        }

                        order.Details.Add(detail);

                        decimal price = (detail.Product?.Price ?? 0) * (100 - (detail.Product?.Discount ?? 0)) / 100;
                        order.TotalPrice += price * detail.Quantity;
                    }
                }
            }
        }

        private void UpdateStatusBar()
        {
            int total = myOrders.Count;
            int active = myOrders.Count(o => o.Status == "Новый");
            int completed = myOrders.Count(o => o.Status == "Завершен");

            lblStatus.Text = $"Всего заказов: {total} | Активных: {active} | Завершенных: {completed}";
        }

        private void DgvMyOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Проверяем, что кликнули по строке с данными и по колонке с кнопкой
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                // Проверяем, что это колонка с кнопкой
                if (dgvMyOrders.Columns[e.ColumnIndex].Name == "DetailsButton")
                {
                    string orderNumber = dgvMyOrders.Rows[e.RowIndex].Cells["OrderNumber"].Value?.ToString();
                    if (!string.IsNullOrEmpty(orderNumber))
                    {
                        var order = myOrders.FirstOrDefault(o => o.OrderNumber == orderNumber);
                        if (order != null)
                        {
                            ShowOrderDetails(order);
                        }
                    }
                }
            }
        }

        private void ShowOrderDetails(Order order)
        {
            string details = $"ЗАКАЗ №{order.OrderNumber}\n" +
                            $"━━━━━━━━━━━━━━━━━━━━\n" +
                            $"Статус: {order.Status}\n" +
                            $"Дата заказа: {order.OrderDate:dd.MM.yyyy}\n" +
                            $"Дата доставки: {order.DeliveryDate:dd.MM.yyyy}\n" +
                            $"Пункт выдачи: {order.PickupPoint}\n" +
                            $"Код получения: {order.PickupCode}\n" +
                            $"━━━━━━━━━━━━━━━━━━━━\n" +
                            $"ТОВАРЫ:\n";

            foreach (var detail in order.Details)
            {
                decimal price = (detail.Product?.Price ?? 0) * (100 - (detail.Product?.Discount ?? 0)) / 100;
                details += $"• {detail.Product?.Name} x{detail.Quantity} = {price * detail.Quantity:C}\n";
            }

            details += $"━━━━━━━━━━━━━━━━━━━━\n";
            details += $"ИТОГО: {order.TotalPrice:C}";

            MessageBox.Show(details, $"Детали заказа №{order.OrderNumber}",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMyOrders();
        }

        private void FilterOrders()
        {
            if (ordersTable == null) return;

            string filter = "";

            // Поиск по номеру заказа
            string search = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                filter = $"OrderNumber LIKE '%{search}%'";
            }

            // Фильтр по статусу
            if (cmbStatus.SelectedItem != null && cmbStatus.SelectedItem.ToString() != "Все")
            {
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += $"Status = '{cmbStatus.SelectedItem}'";
            }

            try
            {
                ordersTable.DefaultView.RowFilter = filter;
            }
            catch (Exception ex)
            {
                // Игнорируем ошибки фильтрации
                Console.WriteLine($"Ошибка фильтрации: {ex.Message}");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterOrders();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterOrders();
        }
    }
}