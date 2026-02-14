namespace OOOBuv
{
    partial class ProductEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtArticle;
        private TextBox txtName;
        private TextBox txtUnit;
        private TextBox txtPrice;
        private TextBox txtSupplier;
        private TextBox txtManufacturer;
        private ComboBox cmbCategory;
        private NumericUpDown nudDiscount;
        private NumericUpDown nudStock;
        private TextBox txtDescription;
        private PictureBox pictureBox;
        private Button btnSelectPhoto;
        private Button btnDeletePhoto;
        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtArticle = new TextBox();
            this.txtName = new TextBox();
            this.txtUnit = new TextBox();
            this.txtPrice = new TextBox();
            this.txtSupplier = new TextBox();
            this.txtManufacturer = new TextBox();
            this.cmbCategory = new ComboBox();
            this.nudDiscount = new NumericUpDown();
            this.nudStock = new NumericUpDown();
            this.txtDescription = new TextBox();
            this.pictureBox = new PictureBox();
            this.btnSelectPhoto = new Button();
            this.btnDeletePhoto = new Button();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.nudDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();

            // УВЕЛИЧИВАЕМ РАЗМЕР ОКНА
            this.ClientSize = new Size(1000, 750);
            this.MinimumSize = new Size(1000, 750);
            this.Text = "Редактирование товара";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9F);

            int leftCol = 20;
            int rightCol = 320; // СМЕЩАЕМ ПРАВЕЕ
            int labelWidth = 120;
            int controlWidth = 300; // УВЕЛИЧИВАЕМ
            int rowHeight = 35;
            int currentRow = 20;

            // Артикул
            Label lblArticle = new Label();
            lblArticle.Text = "Артикул:";
            lblArticle.Location = new Point(leftCol, currentRow);
            lblArticle.Size = new Size(labelWidth, 25);

            this.txtArticle.Location = new Point(rightCol, currentRow);
            this.txtArticle.Size = new Size(controlWidth, 27);

            currentRow = currentRow + rowHeight;

            // Наименование
            Label lblName = new Label();
            lblName.Text = "Наименование:";
            lblName.Location = new Point(leftCol, currentRow);
            lblName.Size = new Size(labelWidth, 25);

            this.txtName.Location = new Point(rightCol, currentRow);
            this.txtName.Size = new Size(controlWidth, 27);

            currentRow = currentRow + rowHeight;

            // Единица измерения
            Label lblUnit = new Label();
            lblUnit.Text = "Ед. измерения:";
            lblUnit.Location = new Point(leftCol, currentRow);
            lblUnit.Size = new Size(labelWidth, 25);

            this.txtUnit.Location = new Point(rightCol, currentRow);
            this.txtUnit.Size = new Size(controlWidth, 27);
            this.txtUnit.Text = "шт.";

            currentRow = currentRow + rowHeight;

            // Цена
            Label lblPrice = new Label();
            lblPrice.Text = "Цена:";
            lblPrice.Location = new Point(leftCol, currentRow);
            lblPrice.Size = new Size(labelWidth, 25);

            this.txtPrice.Location = new Point(rightCol, currentRow);
            this.txtPrice.Size = new Size(controlWidth, 27);

            currentRow = currentRow + rowHeight;

            // Поставщик
            Label lblSupplier = new Label();
            lblSupplier.Text = "Поставщик:";
            lblSupplier.Location = new Point(leftCol, currentRow);
            lblSupplier.Size = new Size(labelWidth, 25);

            this.txtSupplier.Location = new Point(rightCol, currentRow);
            this.txtSupplier.Size = new Size(controlWidth, 27);

            currentRow = currentRow + rowHeight;

            // Производитель
            Label lblManufacturer = new Label();
            lblManufacturer.Text = "Производитель:";
            lblManufacturer.Location = new Point(leftCol, currentRow);
            lblManufacturer.Size = new Size(labelWidth, 25);

            this.txtManufacturer.Location = new Point(rightCol, currentRow);
            this.txtManufacturer.Size = new Size(controlWidth, 27);

            currentRow = currentRow + rowHeight;

            // Категория
            Label lblCategory = new Label();
            lblCategory.Text = "Категория:";
            lblCategory.Location = new Point(leftCol, currentRow);
            lblCategory.Size = new Size(labelWidth, 25);

            this.cmbCategory.Items.AddRange(new object[] { "Мужская обувь", "Женская обувь" });
            this.cmbCategory.Location = new Point(rightCol, currentRow);
            this.cmbCategory.Size = new Size(controlWidth, 28);
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            currentRow = currentRow + rowHeight;

            // Скидка
            Label lblDiscount = new Label();
            lblDiscount.Text = "Скидка %:";
            lblDiscount.Location = new Point(leftCol, currentRow);
            lblDiscount.Size = new Size(labelWidth, 25);

            this.nudDiscount.Location = new Point(rightCol, currentRow);
            this.nudDiscount.Size = new Size(controlWidth, 27);
            this.nudDiscount.Maximum = 100;

            currentRow = currentRow + rowHeight;

            // Количество на складе
            Label lblStock = new Label();
            lblStock.Text = "Кол-во на складе:";
            lblStock.Location = new Point(leftCol, currentRow);
            lblStock.Size = new Size(labelWidth, 25);

            this.nudStock.Location = new Point(rightCol, currentRow);
            this.nudStock.Size = new Size(controlWidth, 27);
            this.nudStock.Maximum = 1000;

            currentRow = currentRow + rowHeight;

            // Описание
            Label lblDescription = new Label();
            lblDescription.Text = "Описание:";
            lblDescription.Location = new Point(leftCol, currentRow);
            lblDescription.Size = new Size(labelWidth, 25);

            this.txtDescription.Location = new Point(rightCol, currentRow);
            this.txtDescription.Size = new Size(controlWidth, 100); // УВЕЛИЧИВАЕМ ВЫСОТУ
            this.txtDescription.Multiline = true;

            currentRow = currentRow + 110;

            // Фото
            Label lblPhoto = new Label();
            lblPhoto.Text = "Фото:";
            lblPhoto.Location = new Point(leftCol, currentRow);
            lblPhoto.Size = new Size(labelWidth, 25);

            this.pictureBox.Location = new Point(rightCol, currentRow);
            this.pictureBox.Size = new Size(200, 180); // УВЕЛИЧИВАЕМ
            this.pictureBox.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBox.SizeMode = PictureBoxSizeMode.Zoom;

            currentRow = currentRow + 190;

            this.btnSelectPhoto.Text = "Выбрать фото";
            this.btnSelectPhoto.Location = new Point(rightCol, currentRow);
            this.btnSelectPhoto.Size = new Size(140, 35); // УВЕЛИЧИВАЕМ

            this.btnDeletePhoto.Text = "Удалить фото";
            this.btnDeletePhoto.Location = new Point(rightCol + 150, currentRow);
            this.btnDeletePhoto.Size = new Size(140, 35); // УВЕЛИЧИВАЕМ

            currentRow = currentRow + 45;

            // Кнопки - УВЕЛИЧИВАЕМ И СМЕЩАЕМ
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new Point(rightCol - 50, currentRow);
            this.btnSave.Size = new Size(180, 50); // УВЕЛИЧИВАЕМ
            this.btnSave.BackColor = Color.FromArgb(46, 204, 113);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new Point(rightCol + 140, currentRow);
            this.btnCancel.Size = new Size(180, 50); // УВЕЛИЧИВАЕМ
            this.btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            this.Controls.AddRange(new Control[] {
                lblArticle, this.txtArticle,
                lblName, this.txtName,
                lblUnit, this.txtUnit,
                lblPrice, this.txtPrice,
                lblSupplier, this.txtSupplier,
                lblManufacturer, this.txtManufacturer,
                lblCategory, this.cmbCategory,
                lblDiscount, this.nudDiscount,
                lblStock, this.nudStock,
                lblDescription, this.txtDescription,
                lblPhoto, this.pictureBox,
                this.btnSelectPhoto, this.btnDeletePhoto,
                this.btnSave, this.btnCancel
            });

            ((System.ComponentModel.ISupportInitialize)(this.nudDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}