using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OOOBuv.Models;
using OOOBuv;
using OOOBuv.Models;

namespace OOOBuv
{
    public partial class ClientOrderForm : Form
    {
        private Product selectedProduct;
        private List<string> pickupPoints = new List<string>();
        private int quantity = 1;

        public ClientOrderForm(Product product)
        {
            InitializeComponent();
            this.selectedProduct = product;
            LoadPickupPoints();
            DisplayProductInfo();
            GenerateOrderNumber();
            GeneratePickupCode();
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
            if (cmbPickupPoint.Items.Count > 0)
                cmbPickupPoint.SelectedIndex = 0;
        }

        private void DisplayProductInfo()
        {
            lblProductName.Text = selectedProduct.Name;
            lblProductArticle.Text = $"Артикул: {selectedProduct.Article}";
            lblProductPrice.Text = $"Цена: {selectedProduct.Price:C}";

            if (selectedProduct.Discount > 0)
            {
                lblProductDiscount.Text = $"Скидка: {selectedProduct.Discount}%";
                lblProductFinalPrice.Text = $"Итого: {selectedProduct.DiscountedPrice * quantity:C}";
                lblProductFinalPrice.ForeColor = Color.Red;
            }
            else
            {
                lblProductDiscount.Text = "Скидка: нет";
                lblProductFinalPrice.Text = $"Итого: {selectedProduct.Price * quantity:C}";
            }

            lblStock.Text = $"Доступно: {selectedProduct.StockQuantity} шт.";
            if (selectedProduct.StockQuantity <= 0)
            {
                lblStock.ForeColor = Color.Red;
                btnConfirm.Enabled = false;
            }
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

        private void nudQuantity_ValueChanged(object sender, EventArgs e)
        {
            quantity = (int)nudQuantity.Value;

            if (quantity > selectedProduct.StockQuantity)
            {
                MessageBox.Show($"Доступно только {selectedProduct.StockQuantity} шт.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudQuantity.Value = selectedProduct.StockQuantity;
                quantity = selectedProduct.StockQuantity;
            }

            // Обновляем итоговую цену
            if (selectedProduct.Discount > 0)
                lblProductFinalPrice.Text = $"Итого: {selectedProduct.DiscountedPrice * quantity:C}";
            else
                lblProductFinalPrice.Text = $"Итого: {selectedProduct.Price * quantity:C}";
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cmbPickupPoint.SelectedItem == null)
            {
                MessageBox.Show("Выберите пункт выдачи", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // Создаем заказ
                    string insertOrder = @"INSERT INTO Orders 
                        (OrderNumber, OrderDate, DeliveryDate, PickupPoint, ClientFullName, PickupCode, Status) 
                        VALUES 
                        (@number, @orderDate, @deliveryDate, @pickup, @client, @code, 'Новый');
                        SELECT last_insert_rowid();";

                    int orderId;
                    using (var cmd = new SQLiteCommand(insertOrder, connection))
                    {
                        cmd.Parameters.AddWithValue("@number", txtOrderNumber.Text);
                        cmd.Parameters.AddWithValue("@orderDate", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@deliveryDate", DateTime.Now.AddDays(14).ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@pickup", cmbPickupPoint.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@client", LoginForm.CurrentUser.FullName);
                        cmd.Parameters.AddWithValue("@code", txtPickupCode.Text);

                        orderId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Добавляем детали заказа
                    string insertDetail = @"INSERT INTO OrderDetails (OrderId, ProductArticle, Quantity) 
                        VALUES (@orderId, @article, @quantity)";
                    using (var cmd = new SQLiteCommand(insertDetail, connection))
                    {
                        cmd.Parameters.AddWithValue("@orderId", orderId);
                        cmd.Parameters.AddWithValue("@article", selectedProduct.Article);
                        cmd.Parameters.AddWithValue("@quantity", quantity);
                        cmd.ExecuteNonQuery();
                    }

                    // Обновляем количество на складе
                    string updateStock = @"UPDATE Products SET StockQuantity = StockQuantity - @quantity 
                        WHERE Article = @article";
                    using (var cmd = new SQLiteCommand(updateStock, connection))
                    {
                        cmd.Parameters.AddWithValue("@quantity", quantity);
                        cmd.Parameters.AddWithValue("@article", selectedProduct.Article);
                        cmd.ExecuteNonQuery();
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ClientOrderForm_Load(object sender, EventArgs e)
        {

        }
    }
}