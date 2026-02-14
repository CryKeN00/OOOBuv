using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OOOBuv.Models;
using OOOBuv;
using OOOBuv.Models;

namespace OOOBuv
{
    public partial class ProductsForm : Form
    {
        private List<Product> products = new List<Product>();
        private DataTable productsTable;
        private bool isAdminOrManager => LoginForm.CurrentUser != null &&
            (LoginForm.CurrentUser.Role == "Администратор" || LoginForm.CurrentUser.Role == "Менеджер");
        private bool isAdmin => LoginForm.CurrentUser?.Role == "Администратор";
        private bool isClient => LoginForm.CurrentUser?.Role == "Авторизированный клиент";

        public ProductsForm()
        {
            InitializeComponent();
            ConfigureAccess();
            LoadProducts();
            SetupDataGridView();
        }

        private void ConfigureAccess()
        {
            if (!isAdminOrManager && !isClient)
            {
                // Гости - только просмотр
                panelActions.Visible = false;
                btnBuy.Visible = false;
            }
            else if (isClient)
            {
                // Клиенты - могут покупать
                panelActions.Visible = true;
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
                btnBuy.Visible = true;
                btnBuy.Text = "🛒 Купить выбранный";
                btnBuy.Location = new Point(515, 15);
                btnBuy.BackColor = Color.FromArgb(155, 89, 182);
            }
            else if (isAdminOrManager)
            {
                // Админы и менеджеры - управление
                btnBuy.Visible = false;
                btnAdd.Visible = true;
                btnEdit.Visible = true;
                btnEdit.Enabled = false;
                btnDelete.Visible = isAdmin;
                btnDelete.Enabled = false;
            }

            // Настройка заголовка в зависимости от роли
            if (isClient)
            {
                lblTitle.Text = "🛍️ КАТАЛОГ ТОВАРОВ";
            }
            else if (isAdminOrManager)
            {
                lblTitle.Text = "📋 УПРАВЛЕНИЕ ТОВАРАМИ";
            }
            else
            {
                lblTitle.Text = "👀 ПРОСМОТР ТОВАРОВ";
            }
        }

        private void SetupDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();

            // Основные колонки
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Артикул",
                DataPropertyName = "Article",
                Width = 100,
                ReadOnly = true,
                Name = "Article"
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Наименование",
                DataPropertyName = "Name",
                Width = 200,
                ReadOnly = true,
                Name = "Name"
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Категория",
                DataPropertyName = "Category",
                Width = 120,
                ReadOnly = true,
                Name = "Category"
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Производитель",
                DataPropertyName = "Manufacturer",
                Width = 120,
                ReadOnly = true,
                Name = "Manufacturer"
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Цена",
                DataPropertyName = "Price",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" },
                ReadOnly = true,
                Name = "Price"
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Скидка %",
                DataPropertyName = "Discount",
                Width = 80,
                ReadOnly = true,
                Name = "Discount"
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Цена со скидкой",
                DataPropertyName = "DiscountedPrice",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" },
                ReadOnly = true,
                Name = "DiscountedPrice"
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "На складе",
                DataPropertyName = "StockQuantity",
                Width = 80,
                ReadOnly = true,
                Name = "StockQuantity"
            });

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Поставщик",
                DataPropertyName = "Supplier",
                Width = 150,
                ReadOnly = true,
                Name = "Supplier"
            });

            // Добавляем колонку с кнопкой "Купить" для клиентов
            if (isClient)
            {
                DataGridViewButtonColumn buyColumn = new DataGridViewButtonColumn
                {
                    HeaderText = "Действие",
                    Text = "🛒 Купить",
                    UseColumnTextForButtonValue = true,
                    Width = 80,
                    Name = "BuyButton"
                };
                buyColumn.DefaultCellStyle.BackColor = Color.FromArgb(155, 89, 182);
                buyColumn.DefaultCellStyle.ForeColor = Color.White;
                buyColumn.FlatStyle = FlatStyle.Flat;
                dgvProducts.Columns.Add(buyColumn);
            }

            // Настройка внешнего вида
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvProducts.ColumnHeadersHeight = 40;
            dgvProducts.RowTemplate.Height = 35;
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(236, 240, 241);
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Подключаем события
            dgvProducts.DataBindingComplete += DgvProducts_DataBindingComplete;
            dgvProducts.RowPostPaint += DgvProducts_RowPostPaint;

            if (isClient)
            {
                dgvProducts.CellClick += DgvProducts_CellClick;
            }

            if (isAdminOrManager)
            {
                dgvProducts.CellDoubleClick += DgvProducts_CellDoubleClick;
                dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;
            }
        }

        private void DgvProducts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // После загрузки данных применяем форматирование строк
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.Cells["StockQuantity"].Value != null)
                {
                    int stock = Convert.ToInt32(row.Cells["StockQuantity"].Value);
                    if (stock == 0)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                    }
                    else if (stock < 5)
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 200);
                    }
                }
            }
        }

        private void DgvProducts_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            // Альтернативный способ форматирования строк
            var row = dgvProducts.Rows[e.RowIndex];
            if (row.Cells["StockQuantity"].Value != null)
            {
                int stock = Convert.ToInt32(row.Cells["StockQuantity"].Value);
                if (stock == 0)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else if (stock < 5)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 200);
                }
            }
        }

        private void LoadProducts()
        {
            products.Clear();
            productsTable = new DataTable();

            // Явно определяем колонки с типами данных
            productsTable.Columns.Add("Article", typeof(string));
            productsTable.Columns.Add("Name", typeof(string));
            productsTable.Columns.Add("Category", typeof(string));
            productsTable.Columns.Add("Manufacturer", typeof(string));
            productsTable.Columns.Add("Price", typeof(decimal));
            productsTable.Columns.Add("Discount", typeof(int));
            productsTable.Columns.Add("DiscountedPrice", typeof(decimal));
            productsTable.Columns.Add("StockQuantity", typeof(int));
            productsTable.Columns.Add("Supplier", typeof(string));

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Products ORDER BY Id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var product = new Product
                            {
                                Id = reader.GetInt32(0),
                                Article = reader.GetString(1),
                                Name = reader.GetString(2),
                                Unit = reader.GetString(3),
                                Price = reader.GetDecimal(4),
                                Supplier = reader.GetString(5),
                                Manufacturer = reader.GetString(6),
                                Category = reader.GetString(7),
                                Discount = reader.GetInt32(8),
                                StockQuantity = reader.GetInt32(9),
                                Description = reader.GetString(10),
                                Photo = reader.IsDBNull(11) ? "" : reader.GetString(11)
                            };
                            products.Add(product);

                            DataRow row = productsTable.NewRow();
                            row["Article"] = product.Article;
                            row["Name"] = product.Name;
                            row["Category"] = product.Category;
                            row["Manufacturer"] = product.Manufacturer;
                            row["Price"] = product.Price;
                            row["Discount"] = product.Discount;
                            row["DiscountedPrice"] = product.DiscountedPrice;
                            row["StockQuantity"] = product.StockQuantity;
                            row["Supplier"] = product.Supplier;

                            productsTable.Rows.Add(row);
                        }
                    }
                }
            }

            // Загружаем производителей для фильтра
            LoadManufacturers();

            dgvProducts.DataSource = productsTable;
            UpdateStatusBar();
        }

        private void LoadManufacturers()
        {
            var manufacturers = products.Select(p => p.Manufacturer).Distinct().OrderBy(m => m).ToList();
            cmbManufacturer.Items.Clear();
            cmbManufacturer.Items.Add("Все");
            foreach (var manufacturer in manufacturers)
            {
                cmbManufacturer.Items.Add(manufacturer);
            }
            cmbManufacturer.SelectedIndex = 0;
        }

        private void UpdateStatusBar()
        {
            int total = products.Count;
            int inStock = products.Count(p => p.StockQuantity > 0);
            int outOfStock = products.Count(p => p.StockQuantity == 0);
            decimal totalValue = products.Sum(p => p.DiscountedPrice * p.StockQuantity);

            lblStatus.Text = $"Всего: {total} | В наличии: {inStock} | Нет в наличии: {outOfStock} | Общая стоимость: {totalValue:C}";
        }

        private void FilterProducts()
        {
            if (productsTable == null) return;

            string filter = "";

            // Поиск по тексту
            string search = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                filter = $"Name LIKE '%{search}%' OR Article LIKE '%{search}%' OR Manufacturer LIKE '%{search}%' OR Supplier LIKE '%{search}%'";
            }

            // Фильтр по категории
            if (cmbCategory.SelectedItem != null && cmbCategory.SelectedItem.ToString() != "Все")
            {
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += $"Category = '{cmbCategory.SelectedItem}'";
            }

            // Фильтр по производителю
            if (cmbManufacturer.SelectedItem != null && cmbManufacturer.SelectedItem.ToString() != "Все")
            {
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += $"Manufacturer = '{cmbManufacturer.SelectedItem}'";
            }

            // Фильтр по наличию
            if (chkInStockOnly.Checked)
            {
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += "StockQuantity > 0";
            }

            // Фильтр по цене
            if (chkPriceFilter.Checked)
            {
                decimal minPrice = nudMinPrice.Value;
                decimal maxPrice = nudMaxPrice.Value;

                if (minPrice > 0 || maxPrice < 100000)
                {
                    if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                    filter += $"DiscountedPrice >= {minPrice} AND DiscountedPrice <= {maxPrice}";
                }
            }

            try
            {
                productsTable.DefaultView.RowFilter = filter;

                // Обновляем статистику после фильтрации
                var filteredList = productsTable.DefaultView.Cast<DataRowView>().Select(r => r.Row).ToList();
                int filteredTotal = filteredList.Count;
                int filteredInStock = filteredList.Count(r => r["StockQuantity"] != DBNull.Value && Convert.ToInt32(r["StockQuantity"]) > 0);

                lblFilteredCount.Text = $"Отображено: {filteredTotal} товаров (в наличии: {filteredInStock})";
            }
            catch (Exception ex)
            {
                // Игнорируем ошибки фильтрации
                Console.WriteLine($"Ошибка фильтрации: {ex.Message}");
            }
        }

        private void SortProducts()
        {
            if (productsTable == null) return;

            string sort = "";

            if (rbNameAsc.Checked)
                sort = "Name ASC";
            else if (rbNameDesc.Checked)
                sort = "Name DESC";
            else if (rbPriceAsc.Checked)
                sort = "DiscountedPrice ASC";
            else if (rbPriceDesc.Checked)
                sort = "DiscountedPrice DESC";
            else if (rbDiscountAsc.Checked)
                sort = "Discount ASC";
            else if (rbDiscountDesc.Checked)
                sort = "Discount DESC";

            productsTable.DefaultView.Sort = sort;
        }

        private void DgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Проверяем, что кликнули по строке с данными (не по заголовку)
            if (e.RowIndex < 0) return;

            // Для клиентов - обработка нажатия на кнопку "Купить"
            if (isClient && e.ColumnIndex >= 0 && dgvProducts.Columns[e.ColumnIndex].Name == "BuyButton")
            {
                string article = dgvProducts.Rows[e.RowIndex].Cells["Article"].Value?.ToString();
                if (string.IsNullOrEmpty(article)) return;

                var product = products.FirstOrDefault(p => p.Article == article);

                if (product != null)
                {
                    if (product.StockQuantity <= 0)
                    {
                        MessageBox.Show("Товара нет в наличии!", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Открываем форму оформления заказа
                    using (var form = new ClientOrderForm(product))
                    {
                        if (form.ShowDialog() == DialogResult.OK)
                        {
                            LoadProducts(); // Обновляем количество на складе
                        }
                    }
                }
            }
        }

        private void DgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Проверяем, что кликнули по строке с данными (не по заголовку)
            if (e.RowIndex < 0) return;

            // Для админов и менеджеров - двойной клик для редактирования
            if (isAdminOrManager)
            {
                string article = dgvProducts.Rows[e.RowIndex].Cells["Article"].Value?.ToString();
                if (string.IsNullOrEmpty(article)) return;

                var product = products.FirstOrDefault(p => p.Article == article);
                if (product != null)
                {
                    EditProduct(product);
                }
            }
        }

        private void DgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            // Обновление состояния кнопок при изменении выделения
            if (isAdminOrManager)
            {
                btnEdit.Enabled = dgvProducts.SelectedRows.Count > 0;
                btnDelete.Enabled = isAdmin && dgvProducts.SelectedRows.Count > 0;
            }
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            // Кнопка "Купить выбранный" для клиентов
            if (dgvProducts.SelectedRows.Count > 0 && isClient)
            {
                string article = dgvProducts.SelectedRows[0].Cells["Article"].Value?.ToString();
                if (string.IsNullOrEmpty(article)) return;

                var product = products.FirstOrDefault(p => p.Article == article);

                if (product != null)
                {
                    if (product.StockQuantity <= 0)
                    {
                        MessageBox.Show("Товара нет в наличии!", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using (var form = new ClientOrderForm(product))
                    {
                        if (form.ShowDialog() == DialogResult.OK)
                        {
                            LoadProducts();
                        }
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Добавление нового товара (для админов и менеджеров)
            using (var form = new ProductEditForm(null))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                    MessageBox.Show("Товар успешно добавлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Редактирование товара (для админов и менеджеров)
            if (dgvProducts.SelectedRows.Count > 0)
            {
                string article = dgvProducts.SelectedRows[0].Cells["Article"].Value?.ToString();
                if (string.IsNullOrEmpty(article)) return;

                var product = products.FirstOrDefault(p => p.Article == article);
                if (product != null)
                {
                    EditProduct(product);
                }
            }
            else
            {
                MessageBox.Show("Выберите товар для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void EditProduct(Product product)
        {
            using (var form = new ProductEditForm(product))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                    MessageBox.Show("Товар успешно обновлен!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Удаление товара (только для администратора)
            if (dgvProducts.SelectedRows.Count > 0 && isAdmin)
            {
                string article = dgvProducts.SelectedRows[0].Cells["Article"].Value?.ToString();
                if (string.IsNullOrEmpty(article)) return;

                var product = products.FirstOrDefault(p => p.Article == article);

                if (product != null)
                {
                    var result = MessageBox.Show($"Удалить товар \"{product.Name}\"?\n\n" +
                        "Внимание! Товар не должен присутствовать в заказах.",
                        "Подтверждение удаления",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        DeleteProduct(product);
                    }
                }
            }
        }

        private void DeleteProduct(Product product)
        {
            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    // Проверяем, есть ли товар в заказах
                    string checkQuery = "SELECT COUNT(*) FROM OrderDetails WHERE ProductArticle = @article";
                    using (var checkCmd = new SQLiteCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@article", product.Article);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Удаляем товар
                    string deleteQuery = "DELETE FROM Products WHERE Id = @id";
                    using (var deleteCmd = new SQLiteCommand(deleteQuery, connection))
                    {
                        deleteCmd.Parameters.AddWithValue("@id", product.Id);
                        deleteCmd.ExecuteNonQuery();
                    }
                }

                LoadProducts();
                MessageBox.Show("Товар успешно удален!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении товара: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // Обновление данных
            LoadProducts();
            txtSearch.Clear();
            cmbCategory.SelectedIndex = 0;
            cmbManufacturer.SelectedIndex = 0;
            chkInStockOnly.Checked = false;
            chkPriceFilter.Checked = false;
            nudMinPrice.Value = 0;
            nudMaxPrice.Value = 100000;
            rbNameAsc.Checked = true;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            // Сброс всех фильтров
            txtSearch.Clear();
            cmbCategory.SelectedIndex = 0;
            cmbManufacturer.SelectedIndex = 0;
            chkInStockOnly.Checked = false;
            chkPriceFilter.Checked = false;
            nudMinPrice.Value = 0;
            nudMaxPrice.Value = 100000;
            rbNameAsc.Checked = true;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterProducts();
            SortProducts();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterProducts();
            SortProducts();
        }

        private void cmbManufacturer_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterProducts();
            SortProducts();
        }

        private void chkInStockOnly_CheckedChanged(object sender, EventArgs e)
        {
            FilterProducts();
            SortProducts();
        }

        private void chkPriceFilter_CheckedChanged(object sender, EventArgs e)
        {
            nudMinPrice.Enabled = chkPriceFilter.Checked;
            nudMaxPrice.Enabled = chkPriceFilter.Checked;
            FilterProducts();
            SortProducts();
        }

        private void nudMinPrice_ValueChanged(object sender, EventArgs e)
        {
            if (chkPriceFilter.Checked)
            {
                if (nudMinPrice.Value > nudMaxPrice.Value)
                {
                    nudMinPrice.Value = nudMaxPrice.Value;
                }
                FilterProducts();
                SortProducts();
            }
        }

        private void nudMaxPrice_ValueChanged(object sender, EventArgs e)
        {
            if (chkPriceFilter.Checked)
            {
                if (nudMaxPrice.Value < nudMinPrice.Value)
                {
                    nudMaxPrice.Value = nudMinPrice.Value;
                }
                FilterProducts();
                SortProducts();
            }
        }

        private void sort_CheckedChanged(object sender, EventArgs e)
        {
            SortProducts();
        }
    }
}