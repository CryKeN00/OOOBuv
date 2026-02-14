using System;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;
using OOOBuv.Models;

namespace OOOBuv
{
    public partial class ProductEditForm : Form
    {
        private Product product;
        private string photoFileName = "";

        public ProductEditForm(Product product = null)
        {
            InitializeComponent();
            this.product = product;

            this.btnSelectPhoto.Click += btnSelectPhoto_Click;
            this.btnDeletePhoto.Click += btnDeletePhoto_Click;
            this.btnSave.Click += btnSave_Click;
            this.btnCancel.Click += btnCancel_Click;

            if (product != null)
            {
                this.Text = "Редактирование товара";
                LoadProductData();
            }
            else
            {
                this.Text = "Добавление товара";
                btnDeletePhoto.Visible = false;
            }
        }

        private void LoadProductData()
        {
            txtArticle.Text = product.Article;
            txtName.Text = product.Name;
            txtUnit.Text = product.Unit;
            txtPrice.Text = product.Price.ToString();
            txtSupplier.Text = product.Supplier;
            txtManufacturer.Text = product.Manufacturer;
            cmbCategory.SelectedItem = product.Category;
            nudDiscount.Value = product.Discount;
            nudStock.Value = product.StockQuantity;
            txtDescription.Text = product.Description;
            photoFileName = product.Photo;

            if (!string.IsNullOrEmpty(photoFileName))
            {
                LoadPhoto();
            }
        }

        private void LoadPhoto()
        {
            string photoPath = Path.Combine(Application.StartupPath, "Photos", photoFileName);
            if (File.Exists(photoPath))
            {
                try
                {
                    pictureBox.Image = Image.FromFile(photoPath);
                }
                catch
                {
                    pictureBox.Image = null;
                }
            }
        }

        private void btnSelectPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string fileName = Path.GetFileName(ofd.FileName);
                        string destPath = Path.Combine(Application.StartupPath, "Photos", fileName);

                        Directory.CreateDirectory(Path.Combine(Application.StartupPath, "Photos"));

                        File.Copy(ofd.FileName, destPath, true);

                        photoFileName = fileName;
                        pictureBox.Image = Image.FromFile(destPath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при загрузке фото: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnDeletePhoto_Click(object sender, EventArgs e)
        {
            photoFileName = "";
            pictureBox.Image = null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArticle.Text))
            {
                MessageBox.Show("Введите артикул", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    if (product == null)
                    {
                        string checkQuery = "SELECT COUNT(*) FROM Products WHERE Article = @article";
                        using (var checkCmd = new SQLiteCommand(checkQuery, connection))
                        {
                            checkCmd.Parameters.AddWithValue("@article", txtArticle.Text.Trim());
                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (count > 0)
                            {
                                MessageBox.Show("Товар с таким артикулом уже существует", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        string query = @"INSERT INTO Products 
                            (Article, Name, Unit, Price, Supplier, Manufacturer, Category, Discount, StockQuantity, Description, Photo) 
                            VALUES 
                            (@article, @name, @unit, @price, @supplier, @manufacturer, @category, @discount, @stock, @description, @photo)";

                        using (var cmd = new SQLiteCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@article", txtArticle.Text.Trim());
                            cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                            cmd.Parameters.AddWithValue("@unit", txtUnit.Text.Trim());
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@supplier", txtSupplier.Text.Trim());
                            cmd.Parameters.AddWithValue("@manufacturer", txtManufacturer.Text.Trim());
                            cmd.Parameters.AddWithValue("@category", cmbCategory.SelectedItem?.ToString() ?? "");
                            cmd.Parameters.AddWithValue("@discount", (int)nudDiscount.Value);
                            cmd.Parameters.AddWithValue("@stock", (int)nudStock.Value);
                            cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim());
                            cmd.Parameters.AddWithValue("@photo", photoFileName);

                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string query = @"UPDATE Products SET 
                            Article = @article,
                            Name = @name,
                            Unit = @unit,
                            Price = @price,
                            Supplier = @supplier,
                            Manufacturer = @manufacturer,
                            Category = @category,
                            Discount = @discount,
                            StockQuantity = @stock,
                            Description = @description,
                            Photo = @photo
                            WHERE Id = @id";

                        using (var cmd = new SQLiteCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@id", product.Id);
                            cmd.Parameters.AddWithValue("@article", txtArticle.Text.Trim());
                            cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                            cmd.Parameters.AddWithValue("@unit", txtUnit.Text.Trim());
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@supplier", txtSupplier.Text.Trim());
                            cmd.Parameters.AddWithValue("@manufacturer", txtManufacturer.Text.Trim());
                            cmd.Parameters.AddWithValue("@category", cmbCategory.SelectedItem?.ToString() ?? "");
                            cmd.Parameters.AddWithValue("@discount", (int)nudDiscount.Value);
                            cmd.Parameters.AddWithValue("@stock", (int)nudStock.Value);
                            cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim());
                            cmd.Parameters.AddWithValue("@photo", photoFileName);

                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtArticle_TextChanged(object sender, EventArgs e)
        {

        }
    }
}