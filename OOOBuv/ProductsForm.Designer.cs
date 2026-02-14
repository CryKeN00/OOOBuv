namespace OOOBuv
{
    partial class ProductsForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvProducts;
        private Panel panelFilters;
        private Panel panelActions;
        private Panel panelSort;
        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private ComboBox cmbManufacturer;
        private CheckBox chkInStockOnly;
        private CheckBox chkPriceFilter;
        private NumericUpDown nudMinPrice;
        private NumericUpDown nudMaxPrice;
        private RadioButton rbNameAsc;
        private RadioButton rbNameDesc;
        private RadioButton rbPriceAsc;
        private RadioButton rbPriceDesc;
        private RadioButton rbDiscountAsc;
        private RadioButton rbDiscountDesc;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnReset;
        private Button btnBuy;
        private Label lblStatus;
        private Label lblFilteredCount;
        private Label lblTitle;
        private Label lblSearch;
        private Label lblCategory;
        private Label lblManufacturer;
        private Label lblPriceRange;
        private Label lblSort;
        private GroupBox gbFilters;
        private GroupBox gbSort;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvProducts = new DataGridView();
            panelFilters = new Panel();
            panelSort = new Panel();
            panelActions = new Panel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            btnBuy = new Button();
            lblStatus = new Label();
            gbFilters = new GroupBox();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblManufacturer = new Label();
            cmbManufacturer = new ComboBox();
            chkInStockOnly = new CheckBox();
            chkPriceFilter = new CheckBox();
            nudMinPrice = new NumericUpDown();
            lblPriceRange = new Label();
            nudMaxPrice = new NumericUpDown();
            btnReset = new Button();
            gbSort = new GroupBox();
            rbNameAsc = new RadioButton();
            rbNameDesc = new RadioButton();
            rbPriceAsc = new RadioButton();
            rbPriceDesc = new RadioButton();
            rbDiscountAsc = new RadioButton();
            rbDiscountDesc = new RadioButton();
            lblFilteredCount = new Label();
            lblTitle = new Label();
            lblSort = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            panelActions.SuspendLayout();
            gbFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxPrice).BeginInit();
            gbSort.SuspendLayout();
            SuspendLayout();
            // 
            // dgvProducts
            // 
            dgvProducts.Location = new Point(20, 230);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.Size = new Size(1110, 430);
            dgvProducts.TabIndex = 3;
            // 
            // panelFilters
            // 
            panelFilters.Location = new Point(0, 0);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(200, 100);
            panelFilters.TabIndex = 0;
            // 
            // panelSort
            // 
            panelSort.Location = new Point(0, 0);
            panelSort.Name = "panelSort";
            panelSort.Size = new Size(200, 100);
            panelSort.TabIndex = 0;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.FromArgb(236, 240, 241);
            panelActions.BorderStyle = BorderStyle.FixedSingle;
            panelActions.Controls.Add(btnAdd);
            panelActions.Controls.Add(btnEdit);
            panelActions.Controls.Add(btnDelete);
            panelActions.Controls.Add(btnRefresh);
            panelActions.Controls.Add(btnBuy);
            panelActions.Controls.Add(lblStatus);
            panelActions.Location = new Point(20, 670);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1110, 60);
            panelActions.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(46, 204, 113);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(15, 15);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 30);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+ Добавить";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(52, 152, 219);
            btnEdit.Enabled = false;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(145, 15);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(130, 30);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "✎ Редактировать";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.Enabled = false;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(285, 15);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 30);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "✖ Удалить";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(149, 165, 166);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(395, 15);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "↻ Обновить";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnBuy
            // 
            btnBuy.BackColor = Color.FromArgb(52, 152, 219);
            btnBuy.FlatStyle = FlatStyle.Flat;
            btnBuy.ForeColor = Color.White;
            btnBuy.Location = new Point(505, 15);
            btnBuy.Name = "btnBuy";
            btnBuy.Size = new Size(120, 30);
            btnBuy.TabIndex = 4;
            btnBuy.Text = "\U0001f6d2 Купить";
            btnBuy.UseVisualStyleBackColor = false;
            btnBuy.Visible = false;
            btnBuy.Click += btnBuy_Click;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(52, 73, 94);
            lblStatus.Location = new Point(650, 18);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(350, 25);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Всего: 0 | В наличии: 0 | Нет в наличии: 0";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // gbFilters
            // 
            gbFilters.BackColor = Color.FromArgb(249, 249, 249);
            gbFilters.Controls.Add(lblSearch);
            gbFilters.Controls.Add(txtSearch);
            gbFilters.Controls.Add(lblCategory);
            gbFilters.Controls.Add(cmbCategory);
            gbFilters.Controls.Add(lblManufacturer);
            gbFilters.Controls.Add(cmbManufacturer);
            gbFilters.Controls.Add(chkInStockOnly);
            gbFilters.Controls.Add(chkPriceFilter);
            gbFilters.Controls.Add(nudMinPrice);
            gbFilters.Controls.Add(lblPriceRange);
            gbFilters.Controls.Add(nudMaxPrice);
            gbFilters.Controls.Add(btnReset);
            gbFilters.Location = new Point(20, 50);
            gbFilters.Name = "gbFilters";
            gbFilters.Size = new Size(1110, 100);
            gbFilters.TabIndex = 1;
            gbFilters.TabStop = false;
            gbFilters.Text = "🔍 Фильтры";
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(15, 30);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(50, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Поиск:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(70, 27);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(180, 23);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblCategory
            // 
            lblCategory.Location = new Point(270, 30);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(70, 20);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Категория:";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new object[] { "Все", "Мужская обувь", "Женская обувь" });
            cmbCategory.Location = new Point(345, 27);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(140, 23);
            cmbCategory.TabIndex = 3;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // lblManufacturer
            // 
            lblManufacturer.Location = new Point(500, 30);
            lblManufacturer.Name = "lblManufacturer";
            lblManufacturer.Size = new Size(100, 20);
            lblManufacturer.TabIndex = 4;
            lblManufacturer.Text = "Производитель:";
            // 
            // cmbManufacturer
            // 
            cmbManufacturer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbManufacturer.Location = new Point(605, 27);
            cmbManufacturer.Name = "cmbManufacturer";
            cmbManufacturer.Size = new Size(140, 23);
            cmbManufacturer.TabIndex = 5;
            cmbManufacturer.SelectedIndexChanged += cmbManufacturer_SelectedIndexChanged;
            // 
            // chkInStockOnly
            // 
            chkInStockOnly.Location = new Point(760, 28);
            chkInStockOnly.Name = "chkInStockOnly";
            chkInStockOnly.Size = new Size(140, 25);
            chkInStockOnly.TabIndex = 6;
            chkInStockOnly.Text = "✅ Только в наличии";
            chkInStockOnly.CheckedChanged += chkInStockOnly_CheckedChanged;
            // 
            // chkPriceFilter
            // 
            chkPriceFilter.Location = new Point(15, 65);
            chkPriceFilter.Name = "chkPriceFilter";
            chkPriceFilter.Size = new Size(120, 25);
            chkPriceFilter.TabIndex = 7;
            chkPriceFilter.Text = "💰 Диапазон цен:";
            chkPriceFilter.CheckedChanged += chkPriceFilter_CheckedChanged;
            // 
            // nudMinPrice
            // 
            nudMinPrice.Enabled = false;
            nudMinPrice.Location = new Point(140, 65);
            nudMinPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMinPrice.Name = "nudMinPrice";
            nudMinPrice.Size = new Size(80, 23);
            nudMinPrice.TabIndex = 8;
            nudMinPrice.ValueChanged += nudMinPrice_ValueChanged;
            // 
            // lblPriceRange
            // 
            lblPriceRange.Location = new Point(225, 68);
            lblPriceRange.Name = "lblPriceRange";
            lblPriceRange.Size = new Size(20, 20);
            lblPriceRange.TabIndex = 9;
            lblPriceRange.Text = "—";
            lblPriceRange.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // nudMaxPrice
            // 
            nudMaxPrice.Enabled = false;
            nudMaxPrice.Location = new Point(250, 65);
            nudMaxPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMaxPrice.Name = "nudMaxPrice";
            nudMaxPrice.Size = new Size(80, 23);
            nudMaxPrice.TabIndex = 10;
            nudMaxPrice.Value = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMaxPrice.ValueChanged += nudMaxPrice_ValueChanged;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(149, 165, 166);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(900, 60);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(150, 30);
            btnReset.TabIndex = 11;
            btnReset.Text = "↺ Сбросить фильтры";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // gbSort
            // 
            gbSort.BackColor = Color.FromArgb(249, 249, 249);
            gbSort.Controls.Add(rbNameAsc);
            gbSort.Controls.Add(rbNameDesc);
            gbSort.Controls.Add(rbPriceAsc);
            gbSort.Controls.Add(rbPriceDesc);
            gbSort.Controls.Add(rbDiscountAsc);
            gbSort.Controls.Add(rbDiscountDesc);
            gbSort.Location = new Point(20, 160);
            gbSort.Name = "gbSort";
            gbSort.Size = new Size(1110, 60);
            gbSort.TabIndex = 2;
            gbSort.TabStop = false;
            gbSort.Text = "📊 Сортировка";
            // 
            // rbNameAsc
            // 
            rbNameAsc.Checked = true;
            rbNameAsc.Location = new Point(15, 25);
            rbNameAsc.Name = "rbNameAsc";
            rbNameAsc.Size = new Size(130, 25);
            rbNameAsc.TabIndex = 0;
            rbNameAsc.TabStop = true;
            rbNameAsc.Text = "📝 Название (А-Я)";
            rbNameAsc.CheckedChanged += sort_CheckedChanged;
            // 
            // rbNameDesc
            // 
            rbNameDesc.Location = new Point(150, 25);
            rbNameDesc.Name = "rbNameDesc";
            rbNameDesc.Size = new Size(130, 25);
            rbNameDesc.TabIndex = 1;
            rbNameDesc.Text = "📝 Название (Я-А)";
            rbNameDesc.CheckedChanged += sort_CheckedChanged;
            // 
            // rbPriceAsc
            // 
            rbPriceAsc.Location = new Point(285, 25);
            rbPriceAsc.Name = "rbPriceAsc";
            rbPriceAsc.Size = new Size(120, 25);
            rbPriceAsc.TabIndex = 2;
            rbPriceAsc.Text = "💰 Цена (возр.)";
            rbPriceAsc.CheckedChanged += sort_CheckedChanged;
            // 
            // rbPriceDesc
            // 
            rbPriceDesc.Location = new Point(410, 25);
            rbPriceDesc.Name = "rbPriceDesc";
            rbPriceDesc.Size = new Size(120, 25);
            rbPriceDesc.TabIndex = 3;
            rbPriceDesc.Text = "💰 Цена (убыв.)";
            rbPriceDesc.CheckedChanged += sort_CheckedChanged;
            // 
            // rbDiscountAsc
            // 
            rbDiscountAsc.Location = new Point(535, 25);
            rbDiscountAsc.Name = "rbDiscountAsc";
            rbDiscountAsc.Size = new Size(130, 25);
            rbDiscountAsc.TabIndex = 4;
            rbDiscountAsc.Text = "🏷️ Скидка (возр.)";
            rbDiscountAsc.CheckedChanged += sort_CheckedChanged;
            // 
            // rbDiscountDesc
            // 
            rbDiscountDesc.Location = new Point(670, 25);
            rbDiscountDesc.Name = "rbDiscountDesc";
            rbDiscountDesc.Size = new Size(130, 25);
            rbDiscountDesc.TabIndex = 5;
            rbDiscountDesc.Text = "🏷️ Скидка (убыв.)";
            rbDiscountDesc.CheckedChanged += sort_CheckedChanged;
            // 
            // lblFilteredCount
            // 
            lblFilteredCount.Font = new Font("Segoe UI", 8F, FontStyle.Italic);
            lblFilteredCount.ForeColor = Color.Gray;
            lblFilteredCount.Location = new Point(850, 45);
            lblFilteredCount.Name = "lblFilteredCount";
            lblFilteredCount.Size = new Size(250, 20);
            lblFilteredCount.TabIndex = 5;
            lblFilteredCount.Text = "Отображено: 0 товаров";
            lblFilteredCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(52, 73, 94);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📋 УПРАВЛЕНИЕ ТОВАРАМИ";
            // 
            // lblSort
            // 
            lblSort.Location = new Point(0, 0);
            lblSort.Name = "lblSort";
            lblSort.Size = new Size(100, 23);
            lblSort.TabIndex = 0;
            // 
            // ProductsForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(1486, 526);
            Controls.Add(lblTitle);
            Controls.Add(gbFilters);
            Controls.Add(gbSort);
            Controls.Add(dgvProducts);
            Controls.Add(panelActions);
            Controls.Add(lblFilteredCount);
            Font = new Font("Segoe UI", 9F);
            Name = "ProductsForm";
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            panelActions.ResumeLayout(false);
            gbFilters.ResumeLayout(false);
            gbFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMaxPrice).EndInit();
            gbSort.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}