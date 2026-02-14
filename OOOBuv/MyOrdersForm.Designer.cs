namespace OOOBuv
{
    partial class MyOrdersForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvMyOrders;
        private Panel panelFilters;
        private Panel panelBottom;
        private TextBox txtSearch;
        private ComboBox cmbStatus;
        private Button btnRefresh;
        private Label lblStatus;
        private Label lblSearch;
        private Label lblStatusFilter;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvMyOrders = new DataGridView();
            panelFilters = new Panel();
            lblTitle = new Label();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblStatusFilter = new Label();
            cmbStatus = new ComboBox();
            btnRefresh = new Button();
            panelBottom = new Panel();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMyOrders).BeginInit();
            panelFilters.SuspendLayout();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // dgvMyOrders
            // 
            dgvMyOrders.Dock = DockStyle.Fill;
            dgvMyOrders.Location = new Point(0, 70);
            dgvMyOrders.Name = "dgvMyOrders";
            dgvMyOrders.Size = new Size(1486, 406);
            dgvMyOrders.TabIndex = 0;
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.FromArgb(236, 240, 241);
            panelFilters.Controls.Add(lblTitle);
            panelFilters.Controls.Add(lblSearch);
            panelFilters.Controls.Add(txtSearch);
            panelFilters.Controls.Add(lblStatusFilter);
            panelFilters.Controls.Add(cmbStatus);
            panelFilters.Controls.Add(btnRefresh);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(0, 0);
            panelFilters.Name = "panelFilters";
            panelFilters.Padding = new Padding(10);
            panelFilters.Size = new Size(1486, 70);
            panelFilters.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 23);
            lblTitle.TabIndex = 0;
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(15, 50);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(120, 20);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "🔍 Поиск по номеру:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(140, 47);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(150, 23);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.Location = new Point(320, 50);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(60, 20);
            lblStatusFilter.TabIndex = 3;
            lblStatusFilter.Text = "📊 Статус:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "Все", "Новый", "Завершен" });
            cmbStatus.Location = new Point(385, 47);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(120, 23);
            cmbStatus.TabIndex = 4;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(155, 89, 182);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(530, 45);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 30);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "↻ Обновить";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // panelBottom
            // 
            panelBottom.BackColor = Color.FromArgb(236, 240, 241);
            panelBottom.Controls.Add(lblStatus);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 476);
            panelBottom.Name = "panelBottom";
            panelBottom.Padding = new Padding(10);
            panelBottom.Size = new Size(1486, 50);
            panelBottom.TabIndex = 2;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(155, 89, 182);
            lblStatus.Location = new Point(15, 15);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(500, 25);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Всего заказов: 0 | Активных: 0 | Завершенных: 0";
            // 
            // MyOrdersForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(1486, 526);
            Controls.Add(dgvMyOrders);
            Controls.Add(panelFilters);
            Controls.Add(panelBottom);
            Font = new Font("Segoe UI", 9F);
            Name = "MyOrdersForm";
            ((System.ComponentModel.ISupportInitialize)dgvMyOrders).EndInit();
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            panelBottom.ResumeLayout(false);
            ResumeLayout(false);
        }
        private Label lblTitle;
    }
}