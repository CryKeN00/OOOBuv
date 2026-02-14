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
    public partial class OrdersForm : Form
    {
        private List<Order> orders = new List<Order>();
        private DataTable ordersTable;
        private bool isAdminOrManager => LoginForm.CurrentUser != null &&
            (LoginForm.CurrentUser.Role == "Администратор" || LoginForm.CurrentUser.Role == "Менеджер");
        private bool isAdmin => LoginForm.CurrentUser?.Role == "Администратор";

        public OrdersForm()
        {
            InitializeComponent();
            ConfigureAccess();
            LoadOrders();
            SetupDataGridView();
        }

        private void ConfigureAccess()
        {
            if (!isAdminOrManager)
            {
                panelActions.Visible = false;
            }
            if (!isAdmin)
            {
                btnDelete.Visible = false;
            }
        }

        private void SetupDataGridView()
        {
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.Clear();

            // Колонка с номером заказа
            DataGridViewTextBoxColumn colOrderNumber = new DataGridViewTextBoxColumn
            {
                HeaderText = "№ заказа",
                DataPropertyName = "OrderNumber",
                Width = 80,
                Name = "colOrderNumber",
                ReadOnly = true
            };
            dgvOrders.Columns.Add(colOrderNumber);

            // Колонка с датой заказа
            DataGridViewTextBoxColumn colOrderDate = new DataGridViewTextBoxColumn
            {
                HeaderText = "Дата заказа",
                DataPropertyName = "OrderDate",
                Width = 100,
                Name = "colOrderDate",
                ReadOnly = true
            };
            dgvOrders.Columns.Add(colOrderDate);

            // Колонка с датой доставки
            DataGridViewTextBoxColumn colDeliveryDate = new DataGridViewTextBoxColumn
            {
                HeaderText = "Дата доставки",
                DataPropertyName = "DeliveryDate",
                Width = 100,
                Name = "colDeliveryDate",
                ReadOnly = true
            };
            dgvOrders.Columns.Add(colDeliveryDate);

            // Колонка с клиентом
            DataGridViewTextBoxColumn colClient = new DataGridViewTextBoxColumn
            {
                HeaderText = "Клиент",
                DataPropertyName = "ClientFullName",
                Width = 200,
                Name = "colClient",
                ReadOnly = true
            };
            dgvOrders.Columns.Add(colClient);

            // Колонка со статусом
            DataGridViewTextBoxColumn colStatus = new DataGridViewTextBoxColumn
            {
                HeaderText = "Статус",
                DataPropertyName = "Status",
                Width = 100,
                Name = "colStatus",
                ReadOnly = true
            };
            dgvOrders.Columns.Add(colStatus);

            // Колонка с кодом получения
            DataGridViewTextBoxColumn colPickupCode = new DataGridViewTextBoxColumn
            {
                HeaderText = "Код получения",
                DataPropertyName = "PickupCode",
                Width = 100,
                Name = "colPickupCode",
                ReadOnly = true
            };
            dgvOrders.Columns.Add(colPickupCode);

            // Колонка с суммой
            DataGridViewTextBoxColumn colTotalPrice = new DataGridViewTextBoxColumn
            {
                HeaderText = "Сумма",
                DataPropertyName = "TotalPrice",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" },
                Name = "colTotalPrice",
                ReadOnly = true
            };
            dgvOrders.Columns.Add(colTotalPrice);

            // Колонка с пунктом выдачи
            DataGridViewTextBoxColumn colPickupPoint = new DataGridViewTextBoxColumn
            {
                HeaderText = "Пункт выдачи",
                DataPropertyName = "PickupPoint",
                Width = 200,
                Name = "colPickupPoint",
                ReadOnly = true
            };
            dgvOrders.Columns.Add(colPickupPoint);

            // Настройка внешнего вида
            dgvOrders.EnableHeadersVisualStyles = false;
            dgvOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvOrders.ColumnHeadersHeight = 40;
            dgvOrders.RowTemplate.Height = 35;
            dgvOrders.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(236, 240, 241);
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (isAdminOrManager)
            {
                dgvOrders.CellDoubleClick += DgvOrders_CellDoubleClick;
                dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;
            }

            dgvOrders.DataBindingComplete += DgvOrders_DataBindingComplete;
        }

        private void DgvOrders_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Форматируем строки в зависимости от статуса
            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                if (row.Cells["colStatus"].Value != null)
                {
                    string status = row.Cells["colStatus"].Value.ToString();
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

        private void DgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (isAdminOrManager)
            {
                btnEdit.Enabled = dgvOrders.SelectedRows.Count > 0;
                btnDelete.Enabled = isAdmin && dgvOrders.SelectedRows.Count > 0;
            }
        }

        private void LoadOrders()
        {
            orders.Clear();

            // Создаем DataTable с правильными именами колонок
            ordersTable = new DataTable();
            ordersTable.Columns.Add("OrderNumber", typeof(string));
            ordersTable.Columns.Add("OrderDate", typeof(string));
            ordersTable.Columns.Add("DeliveryDate", typeof(string));
            ordersTable.Columns.Add("ClientFullName", typeof(string));
            ordersTable.Columns.Add("Status", typeof(string));
            ordersTable.Columns.Add("PickupCode", typeof(string));
            ordersTable.Columns.Add("TotalPrice", typeof(decimal));
            ordersTable.Columns.Add("PickupPoint", typeof(string));

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Orders ORDER BY OrderDate DESC";
                using (var command = new SQLiteCommand(query, connection))
                {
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

                            // Загружаем детали заказа
                            LoadOrderDetails(order, connection);
                            orders.Add(order);

                            // Добавляем строку в DataTable
                            DataRow row = ordersTable.NewRow();
                            row["OrderNumber"] = order.OrderNumber;
                            row["OrderDate"] = order.OrderDate.ToString("dd.MM.yyyy");
                            row["DeliveryDate"] = order.DeliveryDate.ToString("dd.MM.yyyy");
                            row["ClientFullName"] = order.ClientFullName;
                            row["Status"] = order.Status;
                            row["PickupCode"] = order.PickupCode;
                            row["TotalPrice"] = order.TotalPrice;
                            row["PickupPoint"] = order.PickupPoint;

                            ordersTable.Rows.Add(row);
                        }
                    }
                }
            }

            dgvOrders.DataSource = ordersTable;
            UpdateStatusBar();
            UpdateStatusFilter();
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
                        order.Details.Add(new OrderDetail
                        {
                            Id = reader.GetInt32(0),
                            OrderId = reader.GetInt32(1),
                            ProductArticle = reader.GetString(2),
                            Quantity = reader.GetInt32(3)
                        });
                    }
                }
            }

            // Загружаем информацию о товарах и считаем сумму
            foreach (var detail in order.Details)
            {
                string productQuery = "SELECT * FROM Products WHERE Article = @article";
                using (var cmd = new SQLiteCommand(productQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@article", detail.ProductArticle);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            detail.Product = new Product
                            {
                                Price = reader.GetDecimal(4),
                                Discount = reader.GetInt32(8)
                            };
                            decimal price = detail.Product.Price * (100 - detail.Product.Discount) / 100;
                            order.TotalPrice += price * detail.Quantity;
                        }
                    }
                }
            }
        }

        private void UpdateStatusBar()
        {
            int total = orders.Count;
            int newOrders = orders.Count(o => o.Status == "Новый");
            int completed = orders.Count(o => o.Status == "Завершен");

            lblStatus.Text = $"Всего: {total} | Новых: {newOrders} | Завершенных: {completed}";
        }

        private void UpdateStatusFilter()
        {
            string currentSelection = cmbStatus.SelectedItem?.ToString();

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Все");

            var statuses = orders.Select(o => o.Status).Distinct().OrderBy(s => s).ToList();
            foreach (var status in statuses)
            {
                cmbStatus.Items.Add(status);
            }

            if (!string.IsNullOrEmpty(currentSelection) && cmbStatus.Items.Contains(currentSelection))
            {
                cmbStatus.SelectedItem = currentSelection;
            }
            else
            {
                cmbStatus.SelectedIndex = 0;
            }
        }

        private void FilterOrders()
        {
            if (ordersTable == null) return;

            string filter = "";

            // Поиск по тексту
            string search = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                filter = $"ClientFullName LIKE '%{search}%' OR OrderNumber LIKE '%{search}%' OR PickupCode LIKE '%{search}%'";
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new OrderEditForm(null))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                    MessageBox.Show("Заказ успешно создан!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                string orderNumber = dgvOrders.SelectedRows[0].Cells["colOrderNumber"].Value?.ToString();
                if (!string.IsNullOrEmpty(orderNumber))
                {
                    var order = orders.FirstOrDefault(o => o.OrderNumber == orderNumber);
                    if (order != null)
                    {
                        using (var form = new OrderEditForm(order))
                        {
                            if (form.ShowDialog() == DialogResult.OK)
                            {
                                LoadOrders();
                                MessageBox.Show("Заказ успешно обновлен!", "Успех",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите заказ для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0 && isAdmin)
            {
                string orderNumber = dgvOrders.SelectedRows[0].Cells["colOrderNumber"].Value?.ToString();
                if (!string.IsNullOrEmpty(orderNumber))
                {
                    var order = orders.FirstOrDefault(o => o.OrderNumber == orderNumber);

                    if (order != null)
                    {
                        var result = MessageBox.Show($"Удалить заказ №{order.OrderNumber}?",
                            "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            DeleteOrder(order);
                        }
                    }
                }
            }
        }

        private void DeleteOrder(Order order)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // Сначала удаляем детали заказа
                    string deleteDetails = "DELETE FROM OrderDetails WHERE OrderId = @orderId";
                    using (var cmd = new SQLiteCommand(deleteDetails, connection))
                    {
                        cmd.Parameters.AddWithValue("@orderId", order.Id);
                        cmd.ExecuteNonQuery();
                    }

                    // Затем сам заказ
                    string deleteOrder = "DELETE FROM Orders WHERE Id = @id";
                    using (var cmd = new SQLiteCommand(deleteOrder, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", order.Id);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadOrders();
                MessageBox.Show("Заказ успешно удален!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении заказа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
            txtSearch.Clear();
            cmbStatus.SelectedIndex = 0;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbStatus.SelectedIndex = 0;
        }

        private void DgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && isAdminOrManager)
            {
                string orderNumber = dgvOrders.Rows[e.RowIndex].Cells["colOrderNumber"].Value?.ToString();
                if (!string.IsNullOrEmpty(orderNumber))
                {
                    var order = orders.FirstOrDefault(o => o.OrderNumber == orderNumber);
                    if (order != null)
                    {
                        using (var form = new OrderEditForm(order))
                        {
                            if (form.ShowDialog() == DialogResult.OK)
                            {
                                LoadOrders();
                            }
                        }
                    }
                }
            }
        }
    }
}