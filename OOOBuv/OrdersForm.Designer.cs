namespace OOOBuv
{
    partial class OrdersForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvOrders;
        private Panel panelFilters;
        private Panel panelActions;
        private TextBox txtSearch;
        private ComboBox cmbStatus;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnReset;
        private Label lblStatus;
        private Label lblSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvOrders = new DataGridView();
            panelFilters = new Panel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblStatusFilter = new Label();
            cmbStatus = new ComboBox();
            btnReset = new Button();
            panelActions = new Panel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            lblStatus = new Label();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            panelFilters.SuspendLayout();
            panelActions.SuspendLayout();
            SuspendLayout();
            // 
            // dgvOrders
            // 
            dgvOrders.Location = new Point(20, 120);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.Size = new Size(1110, 500);
            dgvOrders.TabIndex = 2;
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.FromArgb(236, 240, 241);
            panelFilters.BorderStyle = BorderStyle.FixedSingle;
            panelFilters.Controls.Add(lblSearch);
            panelFilters.Controls.Add(txtSearch);
            panelFilters.Controls.Add(lblStatusFilter);
            panelFilters.Controls.Add(cmbStatus);
            panelFilters.Controls.Add(btnReset);
            panelFilters.Location = new Point(20, 50);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(1110, 60);
            panelFilters.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(15, 20);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(60, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "🔍 Поиск:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(80, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblStatusFilter
            // 
            lblStatusFilter.Location = new Point(0, 0);
            lblStatusFilter.Name = "lblStatusFilter";
            lblStatusFilter.Size = new Size(100, 23);
            lblStatusFilter.TabIndex = 2;
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Location = new Point(365, 17);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(150, 23);
            cmbStatus.TabIndex = 3;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(149, 165, 166);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(530, 15);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(100, 30);
            btnReset.TabIndex = 4;
            btnReset.Text = "↺ Сброс";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.FromArgb(236, 240, 241);
            panelActions.BorderStyle = BorderStyle.FixedSingle;
            panelActions.Controls.Add(btnAdd);
            panelActions.Controls.Add(btnEdit);
            panelActions.Controls.Add(btnDelete);
            panelActions.Controls.Add(btnRefresh);
            panelActions.Controls.Add(lblStatus);
            panelActions.Location = new Point(20, 630);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1110, 60);
            panelActions.TabIndex = 3;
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
            btnAdd.Text = "+ Новый заказ";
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
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(52, 73, 94);
            lblStatus.Location = new Point(700, 18);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(350, 25);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Всего: 0 | Новых: 0 | Завершенных: 0";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(100, 23);
            lblTitle.TabIndex = 0;
            // 
            // OrdersForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(1486, 526);
            Controls.Add(lblTitle);
            Controls.Add(panelFilters);
            Controls.Add(dgvOrders);
            Controls.Add(panelActions);
            Font = new Font("Segoe UI", 9F);
            Name = "OrdersForm";
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            panelActions.ResumeLayout(false);
            ResumeLayout(false);
        }
        private Label lblStatusFilter;
        private Label lblTitle;
    }
}