namespace OOOBuv
{
    partial class OrderEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtOrderNumber;
        private DateTimePicker dtpOrderDate;
        private DateTimePicker dtpDeliveryDate;
        private ComboBox cmbPickupPoint;
        private ComboBox cmbClient;
        private TextBox txtPickupCode;
        private ComboBox cmbStatus;
        private ComboBox cmbProduct;
        private NumericUpDown nudQuantity;
        private Button btnAddProduct;
        private Button btnRemoveProduct;
        private DataGridView dgvOrderDetails;
        private Label lblTotal;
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
            this.txtOrderNumber = new TextBox();
            this.dtpOrderDate = new DateTimePicker();
            this.dtpDeliveryDate = new DateTimePicker();
            this.cmbPickupPoint = new ComboBox();
            this.cmbClient = new ComboBox();
            this.txtPickupCode = new TextBox();
            this.cmbStatus = new ComboBox();
            this.cmbProduct = new ComboBox();
            this.nudQuantity = new NumericUpDown();
            this.btnAddProduct = new Button();
            this.btnRemoveProduct = new Button();
            this.dgvOrderDetails = new DataGridView();
            this.lblTotal = new Label();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).BeginInit();
            this.SuspendLayout();

            // УВЕЛИЧИВАЕМ РАЗМЕР ОКНА
            this.ClientSize = new Size(950, 700);
            this.MinimumSize = new Size(950, 700);
            this.Text = "Редактирование заказа";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 9F);

            int leftCol = 20;
            int labelWidth = 120;
            int controlWidth = 250;
            int rowHeight = 35;
            int currentRow = 20;

            // Номер заказа
            Label lblOrderNumber = new Label();
            lblOrderNumber.Text = "Номер заказа:";
            lblOrderNumber.Location = new Point(leftCol, currentRow);
            lblOrderNumber.Size = new Size(labelWidth, 25);

            this.txtOrderNumber.Location = new Point(leftCol + labelWidth, currentRow);
            this.txtOrderNumber.Size = new Size(controlWidth, 27);

            currentRow = currentRow + rowHeight;

            // Дата заказа
            Label lblOrderDate = new Label();
            lblOrderDate.Text = "Дата заказа:";
            lblOrderDate.Location = new Point(leftCol, currentRow);
            lblOrderDate.Size = new Size(labelWidth, 25);

            this.dtpOrderDate.Location = new Point(leftCol + labelWidth, currentRow);
            this.dtpOrderDate.Size = new Size(controlWidth, 27);

            currentRow = currentRow + rowHeight;

            // Дата доставки
            Label lblDeliveryDate = new Label();
            lblDeliveryDate.Text = "Дата доставки:";
            lblDeliveryDate.Location = new Point(leftCol, currentRow);
            lblDeliveryDate.Size = new Size(labelWidth, 25);

            this.dtpDeliveryDate.Location = new Point(leftCol + labelWidth, currentRow);
            this.dtpDeliveryDate.Size = new Size(controlWidth, 27);

            currentRow = currentRow + rowHeight;

            // Пункт выдачи
            Label lblPickupPoint = new Label();
            lblPickupPoint.Text = "Пункт выдачи:";
            lblPickupPoint.Location = new Point(leftCol, currentRow);
            lblPickupPoint.Size = new Size(labelWidth, 25);

            this.cmbPickupPoint.Location = new Point(leftCol + labelWidth, currentRow);
            this.cmbPickupPoint.Size = new Size(controlWidth, 28);
            this.cmbPickupPoint.DropDownStyle = ComboBoxStyle.DropDownList;

            currentRow = currentRow + rowHeight;

            // Клиент
            Label lblClient = new Label();
            lblClient.Text = "Клиент:";
            lblClient.Location = new Point(leftCol, currentRow);
            lblClient.Size = new Size(labelWidth, 25);

            this.cmbClient.Location = new Point(leftCol + labelWidth, currentRow);
            this.cmbClient.Size = new Size(controlWidth, 28);
            this.cmbClient.DropDownStyle = ComboBoxStyle.DropDownList;

            currentRow = currentRow + rowHeight;

            // Код получения
            Label lblPickupCode = new Label();
            lblPickupCode.Text = "Код получения:";
            lblPickupCode.Location = new Point(leftCol, currentRow);
            lblPickupCode.Size = new Size(labelWidth, 25);

            this.txtPickupCode.Location = new Point(leftCol + labelWidth, currentRow);
            this.txtPickupCode.Size = new Size(controlWidth, 27);

            currentRow = currentRow + rowHeight;

            // Статус
            Label lblStatus = new Label();
            lblStatus.Text = "Статус:";
            lblStatus.Location = new Point(leftCol, currentRow);
            lblStatus.Size = new Size(labelWidth, 25);

            this.cmbStatus.Items.AddRange(new object[] { "Новый", "Завершен" });
            this.cmbStatus.Location = new Point(leftCol + labelWidth, currentRow);
            this.cmbStatus.Size = new Size(controlWidth, 28);
            this.cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            currentRow = currentRow + (rowHeight * 2);

            // Товары - УВЕЛИЧИВАЕМ ГРУППУ
            GroupBox gbProducts = new GroupBox();
            gbProducts.Text = "Товары в заказе";
            gbProducts.Location = new Point(leftCol, currentRow);
            gbProducts.Size = new Size(900, 280);

            Label lblProduct = new Label();
            lblProduct.Text = "Товар:";
            lblProduct.Location = new Point(10, 30);
            lblProduct.Size = new Size(50, 25);

            this.cmbProduct.Location = new Point(70, 30);
            this.cmbProduct.Size = new Size(500, 28); // УВЕЛИЧИВАЕМ
            this.cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblQuantity = new Label();
            lblQuantity.Text = "Кол-во:";
            lblQuantity.Location = new Point(580, 30);
            lblQuantity.Size = new Size(50, 25);

            this.nudQuantity.Location = new Point(640, 30);
            this.nudQuantity.Size = new Size(80, 27);
            this.nudQuantity.Minimum = 1;
            this.nudQuantity.Maximum = 100;
            this.nudQuantity.Value = 1;

            this.btnAddProduct.Text = "Добавить";
            this.btnAddProduct.Location = new Point(730, 30);
            this.btnAddProduct.Size = new Size(150, 30); // УВЕЛИЧИВАЕМ

            this.dgvOrderDetails.Location = new Point(10, 70);
            this.dgvOrderDetails.Size = new Size(870, 160); // УВЕЛИЧИВАЕМ
            this.dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderDetails.ReadOnly = true;
            this.dgvOrderDetails.AllowUserToAddRows = false;
            this.dgvOrderDetails.Columns.Add("Article", "Артикул");
            this.dgvOrderDetails.Columns.Add("Name", "Наименование");
            this.dgvOrderDetails.Columns.Add("Quantity", "Кол-во");
            this.dgvOrderDetails.Columns.Add("Price", "Цена");
            this.dgvOrderDetails.Columns.Add("Sum", "Сумма");

            this.btnRemoveProduct.Text = "Удалить выбранный";
            this.btnRemoveProduct.Location = new Point(10, 240);
            this.btnRemoveProduct.Size = new Size(150, 30);

            gbProducts.Controls.Add(lblProduct);
            gbProducts.Controls.Add(this.cmbProduct);
            gbProducts.Controls.Add(lblQuantity);
            gbProducts.Controls.Add(this.nudQuantity);
            gbProducts.Controls.Add(this.btnAddProduct);
            gbProducts.Controls.Add(this.dgvOrderDetails);
            gbProducts.Controls.Add(this.btnRemoveProduct);

            currentRow = currentRow + 300;

            // Итого
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold); // УВЕЛИЧИВАЕМ ШРИФТ
            this.lblTotal.Location = new Point(leftCol + 600, currentRow);
            this.lblTotal.Size = new Size(250, 32);
            this.lblTotal.Text = "Итого: 0 ₽";

            currentRow = currentRow + 50;

            // Кнопки - УВЕЛИЧИВАЕМ И СМЕЩАЕМ
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new Point(leftCol + 500, currentRow);
            this.btnSave.Size = new Size(150, 45); // УВЕЛИЧИВАЕМ
            this.btnSave.BackColor = Color.FromArgb(46, 204, 113);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new Point(leftCol + 670, currentRow);
            this.btnCancel.Size = new Size(150, 45); // УВЕЛИЧИВАЕМ
            this.btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            this.Controls.Add(lblOrderNumber);
            this.Controls.Add(this.txtOrderNumber);
            this.Controls.Add(lblOrderDate);
            this.Controls.Add(this.dtpOrderDate);
            this.Controls.Add(lblDeliveryDate);
            this.Controls.Add(this.dtpDeliveryDate);
            this.Controls.Add(lblPickupPoint);
            this.Controls.Add(this.cmbPickupPoint);
            this.Controls.Add(lblClient);
            this.Controls.Add(this.cmbClient);
            this.Controls.Add(lblPickupCode);
            this.Controls.Add(this.txtPickupCode);
            this.Controls.Add(lblStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(gbProducts);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}