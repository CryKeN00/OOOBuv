using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Windows.Forms;
using OOOBuv.Models;

namespace OOOBuv
{
    public partial class OrderEditForm : Form
    {
        private Order order;
        private List<Product> products = new List<Product>();
        private List<OrderDetail> orderDetails = new List<OrderDetail>();
        private List<string> pickupPoints = new List<string>();
        private List<User> clients = new List<User>();

        public OrderEditForm(Order order = null)
        {
            InitializeComponent();
            this.order = order;

            this.btnAddProduct.Click += btnAddProduct_Click;
            this.btnRemoveProduct.Click += btnRemoveProduct_Click;
            this.btnSave.Click += btnSave_Click;
            this.btnCancel.Click += btnCancel_Click;

            LoadProducts();
            LoadPickupPoints();
            LoadClients();

            if (order != null)
            {
                this.Text = "Редактирование заказа";
                LoadOrderData();
            }
            else
            {
                this.Text = "Новый заказ";
                GenerateOrderNumber();
                dtpOrderDate.Value = DateTime.Now;
                dtpDeliveryDate.Value = DateTime.Now.AddDays(14);
                GeneratePickupCode();
                cmbStatus.SelectedIndex = 0;
            }
        }

        private void LoadProducts()
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Products";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new Product
                            {
                                Id = reader.GetInt32(0),
                                Article = reader.GetString(1),
                                Name = reader.GetString(2),
                                Price = reader.GetDecimal(4),
                                Discount = reader.GetInt32(8)
                            });
                        }
                    }
                }
            }

            foreach (var product in products)
            {
                cmbProduct.Items.Add($"{product.Article} - {product.Name}");
            }
        }

        private void LoadPickupPoints()
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT Address FROM PickupPoints ORDER BY Address";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string address = reader.GetString(0);
                            pickupPoints.Add(address);
                            cmbPickupPoint.Items.Add(address);
                        }
                    }
                }
            }
        }

        private void LoadClients()
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Users WHERE Role = 'Авторизированный клиент' ORDER BY FullName";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            clients.Add(new User
                            {
                                Id = reader.GetInt32(0),
                                FullName = reader.GetString(2)
                            });
                            cmbClient.Items.Add(reader.GetString(2));
                        }
                    }
                }
            }
        }

        private void LoadOrderData()
        {
            txtOrderNumber.Text = order.OrderNumber;
            dtpOrderDate.Value = order.OrderDate;
            dtpDeliveryDate.Value = order.DeliveryDate;
            cmbPickupPoint.SelectedItem = order.PickupPoint;
            cmbClient.SelectedItem = order.ClientFullName;
            txtPickupCode.Text = order.PickupCode;
            cmbStatus.SelectedItem = order.Status;

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM OrderDetails WHERE OrderId = @orderId";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@orderId", order.Id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orderDetails.Add(new OrderDetail
                            {
                                ProductArticle = reader.GetString(2),
                                Quantity = reader.GetInt32(3)
                            });
                        }
                    }
                }
            }

            UpdateOrderDetailsGrid();
        }

        private void GenerateOrderNumber()
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Orders";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    txtOrderNumber.Text = (count + 1).ToString();
                }
            }
        }

        private void GeneratePickupCode()
        {
            Random random = new Random();
            txtPickupCode.Text = random.Next(100, 999).ToString();
        }

        private void UpdateOrderDetailsGrid()
        {
            dgvOrderDetails.Rows.Clear();
            decimal total = 0;

            foreach (var detail in orderDetails)
            {
                var product = products.FirstOrDefault(p => p.Article == detail.ProductArticle);
                if (product != null)
                {
                    decimal price = product.Price * (100 - product.Discount) / 100;
                    decimal sum = price * detail.Quantity;
                    total += sum;

                    dgvOrderDetails.Rows.Add(
                        product.Article,
                        product.Name,
                        detail.Quantity,
                        $"{price:C}",
                        $"{sum:C}"
                    );
                }
            }

            lblTotal.Text = $"Итого: {total:C}";
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((int)nudQuantity.Value <= 0)
            {
                MessageBox.Show("Введите количество", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selected = cmbProduct.SelectedItem.ToString();
            string article = selected.Split('-')[0].Trim();

            var existing = orderDetails.FirstOrDefault(d => d.ProductArticle == article);
            if (existing != null)
            {
                existing.Quantity += (int)nudQuantity.Value;
            }
            else
            {
                orderDetails.Add(new OrderDetail
                {
                    ProductArticle = article,
                    Quantity = (int)nudQuantity.Value
                });
            }

            UpdateOrderDetailsGrid();
            nudQuantity.Value = 1;
        }

        private void btnRemoveProduct_Click(object sender, EventArgs e)
        {
            if (dgvOrderDetails.CurrentRow != null)
            {
                string article = dgvOrderDetails.CurrentRow.Cells[0].Value.ToString();
                var detail = orderDetails.FirstOrDefault(d => d.ProductArticle == article);
                if (detail != null)
                {
                    orderDetails.Remove(detail);
                    UpdateOrderDetailsGrid();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOrderNumber.Text))
            {
                MessageBox.Show("Введите номер заказа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbPickupPoint.SelectedItem == null)
            {
                MessageBox.Show("Выберите пункт выдачи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbClient.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!orderDetails.Any())
            {
                MessageBox.Show("Добавьте товары в заказ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    if (order == null)
                    {
                        string insertOrder = @"INSERT INTO Orders 
                            (OrderNumber, OrderDate, DeliveryDate, PickupPoint, ClientFullName, PickupCode, Status) 
                            VALUES 
                            (@number, @orderDate, @deliveryDate, @pickup, @client, @code, @status);
                            SELECT last_insert_rowid();";

                        int orderId;
                        using (var cmd = new SQLiteCommand(insertOrder, connection))
                        {
                            cmd.Parameters.AddWithValue("@number", txtOrderNumber.Text);
                            cmd.Parameters.AddWithValue("@orderDate", dtpOrderDate.Value.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@deliveryDate", dtpDeliveryDate.Value.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@pickup", cmbPickupPoint.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@client", cmbClient.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@code", txtPickupCode.Text);
                            cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem?.ToString() ?? "Новый");

                            orderId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        foreach (var detail in orderDetails)
                        {
                            string insertDetail = @"INSERT INTO OrderDetails (OrderId, ProductArticle, Quantity) 
                                VALUES (@orderId, @article, @quantity)";
                            using (var cmd = new SQLiteCommand(insertDetail, connection))
                            {
                                cmd.Parameters.AddWithValue("@orderId", orderId);
                                cmd.Parameters.AddWithValue("@article", detail.ProductArticle);
                                cmd.Parameters.AddWithValue("@quantity", detail.Quantity);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    else
                    {
                        string updateOrder = @"UPDATE Orders SET 
                            OrderNumber = @number,
                            OrderDate = @orderDate,
                            DeliveryDate = @deliveryDate,
                            PickupPoint = @pickup,
                            ClientFullName = @client,
                            PickupCode = @code,
                            Status = @status
                            WHERE Id = @id";

                        using (var cmd = new SQLiteCommand(updateOrder, connection))
                        {
                            cmd.Parameters.AddWithValue("@id", order.Id);
                            cmd.Parameters.AddWithValue("@number", txtOrderNumber.Text);
                            cmd.Parameters.AddWithValue("@orderDate", dtpOrderDate.Value.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@deliveryDate", dtpDeliveryDate.Value.ToString("yyyy-MM-dd"));
                            cmd.Parameters.AddWithValue("@pickup", cmbPickupPoint.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@client", cmbClient.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@code", txtPickupCode.Text);
                            cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem?.ToString() ?? "Новый");

                            cmd.ExecuteNonQuery();
                        }

                        string deleteDetails = "DELETE FROM OrderDetails WHERE OrderId = @orderId";
                        using (var cmd = new SQLiteCommand(deleteDetails, connection))
                        {
                            cmd.Parameters.AddWithValue("@orderId", order.Id);
                            cmd.ExecuteNonQuery();
                        }

                        foreach (var detail in orderDetails)
                        {
                            string insertDetail = @"INSERT INTO OrderDetails (OrderId, ProductArticle, Quantity) 
                                VALUES (@orderId, @article, @quantity)";
                            using (var cmd = new SQLiteCommand(insertDetail, connection))
                            {
                                cmd.Parameters.AddWithValue("@orderId", order.Id);
                                cmd.Parameters.AddWithValue("@article", detail.ProductArticle);
                                cmd.Parameters.AddWithValue("@quantity", detail.Quantity);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void OrderEditForm_Load(object sender, EventArgs e)
        {

        }
    }
}