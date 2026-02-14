namespace OOOBuv
{
    partial class ClientOrderForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblProductName;
        private Label lblProductArticle;
        private Label lblProductPrice;
        private Label lblProductDiscount;
        private Label lblProductFinalPrice;
        private Label lblStock;
        private NumericUpDown nudQuantity;
        private ComboBox cmbPickupPoint;
        private TextBox txtOrderNumber;
        private TextBox txtPickupCode;
        private Button btnConfirm;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            nudQuantity = new NumericUpDown();
            cmbPickupPoint = new ComboBox();
            txtOrderNumber = new TextBox();
            txtPickupCode = new TextBox();
            btnConfirm = new Button();
            btnCancel = new Button();
            lblProductName = new Label();
            lblProductArticle = new Label();
            lblProductPrice = new Label();
            lblProductDiscount = new Label();
            lblProductFinalPrice = new Label();
            lblStock = new Label();
            lblTitle = new Label();
            panelProduct = new Panel();
            lblQuantity = new Label();
            lblOrderNumber = new Label();
            lblPickupPoint = new Label();
            lblPickupCode = new Label();
            lblDeliveryInfo = new Label();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            panelProduct.SuspendLayout();
            SuspendLayout();
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(130, 267);
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(100, 25);
            nudQuantity.TabIndex = 3;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.ValueChanged += nudQuantity_ValueChanged;
            // 
            // cmbPickupPoint
            // 
            cmbPickupPoint.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPickupPoint.Location = new Point(130, 367);
            cmbPickupPoint.Name = "cmbPickupPoint";
            cmbPickupPoint.Size = new Size(350, 25);
            cmbPickupPoint.TabIndex = 7;
            // 
            // txtOrderNumber
            // 
            txtOrderNumber.BackColor = Color.FromArgb(240, 240, 240);
            txtOrderNumber.Location = new Point(130, 317);
            txtOrderNumber.Name = "txtOrderNumber";
            txtOrderNumber.ReadOnly = true;
            txtOrderNumber.Size = new Size(150, 25);
            txtOrderNumber.TabIndex = 5;
            // 
            // txtPickupCode
            // 
            txtPickupCode.BackColor = Color.FromArgb(240, 240, 240);
            txtPickupCode.Location = new Point(150, 417);
            txtPickupCode.Name = "txtPickupCode";
            txtPickupCode.ReadOnly = true;
            txtPickupCode.Size = new Size(100, 25);
            txtPickupCode.TabIndex = 9;
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.FromArgb(46, 204, 113);
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(100, 520);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(150, 40);
            btnConfirm.TabIndex = 11;
            btnConfirm.Text = "✅ Подтвердить заказ";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(231, 76, 60);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(270, 520);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(130, 40);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "❌ Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblProductName
            // 
            lblProductName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProductName.Location = new Point(10, 10);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(440, 25);
            lblProductName.TabIndex = 0;
            // 
            // lblProductArticle
            // 
            lblProductArticle.Font = new Font("Segoe UI", 10F);
            lblProductArticle.Location = new Point(10, 40);
            lblProductArticle.Name = "lblProductArticle";
            lblProductArticle.Size = new Size(440, 20);
            lblProductArticle.TabIndex = 1;
            // 
            // lblProductPrice
            // 
            lblProductPrice.Font = new Font("Segoe UI", 10F);
            lblProductPrice.Location = new Point(10, 65);
            lblProductPrice.Name = "lblProductPrice";
            lblProductPrice.Size = new Size(440, 20);
            lblProductPrice.TabIndex = 2;
            // 
            // lblProductDiscount
            // 
            lblProductDiscount.Font = new Font("Segoe UI", 10F);
            lblProductDiscount.ForeColor = Color.Green;
            lblProductDiscount.Location = new Point(10, 90);
            lblProductDiscount.Name = "lblProductDiscount";
            lblProductDiscount.Size = new Size(440, 20);
            lblProductDiscount.TabIndex = 3;
            // 
            // lblProductFinalPrice
            // 
            lblProductFinalPrice.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblProductFinalPrice.ForeColor = Color.FromArgb(52, 152, 219);
            lblProductFinalPrice.Location = new Point(10, 140);
            lblProductFinalPrice.Name = "lblProductFinalPrice";
            lblProductFinalPrice.Size = new Size(440, 30);
            lblProductFinalPrice.TabIndex = 5;
            // 
            // lblStock
            // 
            lblStock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStock.Location = new Point(10, 115);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(440, 20);
            lblStock.TabIndex = 4;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 23);
            lblTitle.TabIndex = 0;
            // 
            // panelProduct
            // 
            panelProduct.Controls.Add(lblProductName);
            panelProduct.Controls.Add(lblProductArticle);
            panelProduct.Controls.Add(lblProductPrice);
            panelProduct.Controls.Add(lblProductDiscount);
            panelProduct.Controls.Add(lblStock);
            panelProduct.Controls.Add(lblProductFinalPrice);
            panelProduct.Location = new Point(0, 0);
            panelProduct.Name = "panelProduct";
            panelProduct.Size = new Size(200, 100);
            panelProduct.TabIndex = 1;
            // 
            // lblQuantity
            // 
            lblQuantity.Location = new Point(0, 0);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(100, 23);
            lblQuantity.TabIndex = 2;
            // 
            // lblOrderNumber
            // 
            lblOrderNumber.Location = new Point(0, 0);
            lblOrderNumber.Name = "lblOrderNumber";
            lblOrderNumber.Size = new Size(100, 23);
            lblOrderNumber.TabIndex = 4;
            // 
            // lblPickupPoint
            // 
            lblPickupPoint.Location = new Point(0, 0);
            lblPickupPoint.Name = "lblPickupPoint";
            lblPickupPoint.Size = new Size(100, 23);
            lblPickupPoint.TabIndex = 6;
            // 
            // lblPickupCode
            // 
            lblPickupCode.Location = new Point(0, 0);
            lblPickupCode.Name = "lblPickupCode";
            lblPickupCode.Size = new Size(100, 23);
            lblPickupCode.TabIndex = 8;
            // 
            // lblDeliveryInfo
            // 
            lblDeliveryInfo.Location = new Point(0, 0);
            lblDeliveryInfo.Name = "lblDeliveryInfo";
            lblDeliveryInfo.Size = new Size(100, 23);
            lblDeliveryInfo.TabIndex = 10;
            // 
            // ClientOrderForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(500, 600);
            Controls.Add(lblTitle);
            Controls.Add(panelProduct);
            Controls.Add(lblQuantity);
            Controls.Add(nudQuantity);
            Controls.Add(lblOrderNumber);
            Controls.Add(txtOrderNumber);
            Controls.Add(lblPickupPoint);
            Controls.Add(cmbPickupPoint);
            Controls.Add(lblPickupCode);
            Controls.Add(txtPickupCode);
            Controls.Add(lblDeliveryInfo);
            Controls.Add(btnConfirm);
            Controls.Add(btnCancel);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ClientOrderForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Оформление заказа";
            Load += ClientOrderForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            panelProduct.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblTitle;
        private Panel panelProduct;
        private Label lblQuantity;
        private Label lblOrderNumber;
        private Label lblPickupPoint;
        private Label lblPickupCode;
        private Label lblDeliveryInfo;
    }
}