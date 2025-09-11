using System.Drawing;
using System.Windows.Forms;

namespace Depot_Manager
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // ----- KHAI BÁO CONTROL -----
        private Panel headerPanel;
        private Label lblAppTitle;
        private Label lblUser;

        private Panel navPanel;
        private Button btnHome;
        private Button btnProducts;
        private Button btnDocs;
        private Button btnReports;
        private Button btnLogout;

        private TabControl tabMain;
        private TabPage tabHome;
        private TabPage tabProducts;
        private TabPage tabLogin;

        // Home
        private Label lblWelcome;

        // Products
        private GroupBox grpSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private CheckedListBox clbFeatures;
        private DataGridView dgvProducts;

        // Login
        private GroupBox grpLogin;
        private Label lblUserName;
        private TextBox txtUser;
        private Label lblPassword;
        private TextBox txtPass;
        private Button btnLogin;
        private Label lblLoginStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            // ===== HEADER =====
            headerPanel = new Panel();
            lblAppTitle = new Label();
            lblUser = new Label();

            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 56;
            headerPanel.BackColor = SystemColors.ControlLight;

            lblAppTitle.AutoSize = true;
            lblAppTitle.Text = "DEPOT MANAGER";
            lblAppTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblAppTitle.Location = new Point(16, 12);

            lblUser.AutoSize = true;
            lblUser.Text = "Chưa đăng nhập";
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUser.Location = new Point(740, 18); // vị trí tạm (sẽ tự co theo Anchor)

            headerPanel.Controls.Add(lblAppTitle);
            headerPanel.Controls.Add(lblUser);

            // ===== NAV LEFT =====
            navPanel = new Panel();
            btnHome = new Button();
            btnProducts = new Button();
            btnDocs = new Button();
            btnReports = new Button();
            btnLogout = new Button();

            navPanel.Dock = DockStyle.Left;
            navPanel.Width = 160;
            navPanel.BackColor = Color.WhiteSmoke;

            btnHome.Text = "Trang chủ";
            btnHome.Dock = DockStyle.Top; btnHome.Height = 40;
            btnHome.Click += btnHome_Click;

            btnProducts.Text = "Sản phẩm";
            btnProducts.Dock = DockStyle.Top; btnProducts.Height = 40;
            btnProducts.Click += btnProducts_Click;

            btnDocs.Text = "Phiếu kho";
            btnDocs.Dock = DockStyle.Top; btnDocs.Height = 40;
            btnDocs.Click += btnDocs_Click;

            btnReports.Text = "Báo cáo";
            btnReports.Dock = DockStyle.Top; btnReports.Height = 40;
            btnReports.Click += btnReports_Click;

            btnLogout.Text = "Đăng xuất";
            btnLogout.Dock = DockStyle.Bottom; btnLogout.Height = 40;
            btnLogout.Enabled = false;
            btnLogout.Click += btnLogout_Click;

            navPanel.Controls.Add(btnReports);
            navPanel.Controls.Add(btnDocs);
            navPanel.Controls.Add(btnProducts);
            navPanel.Controls.Add(btnHome);
            navPanel.Controls.Add(btnLogout);

            // ===== MAIN TABS =====
            tabMain = new TabControl();
            tabHome = new TabPage();
            tabProducts = new TabPage();
            tabLogin = new TabPage();
            tabMain.Dock = DockStyle.Fill;

            tabHome.Text = "Home";
            tabProducts.Text = "Products";
            tabLogin.Text = "Login";

            tabMain.TabPages.AddRange(new[] { tabHome, tabProducts, tabLogin });

            // ===== HOME =====
            lblWelcome = new Label();
            lblWelcome.AutoSize = true;
            lblWelcome.Text = "Chào mừng bạn đến với Depot Manager!\n" +
                              "• Vào tab Products để tìm sản phẩm\n" +
                              "• Vào tab Login để đăng nhập";
            lblWelcome.Location = new Point(24, 24);
            tabHome.Controls.Add(lblWelcome);

            // ===== PRODUCTS =====
            grpSearch = new GroupBox();
            txtSearch = new TextBox();
            btnSearch = new Button();
            clbFeatures = new CheckedListBox();
            dgvProducts = new DataGridView();

            grpSearch.Text = "Tìm kiếm";
            grpSearch.Dock = DockStyle.Top;
            grpSearch.Height = 80;

            txtSearch.PlaceholderText = "Nhập tên hoặc SKU…";
            txtSearch.Location = new Point(16, 32);
            txtSearch.Size = new Size(260, 23);

            btnSearch.Text = "Tìm";
            btnSearch.Location = new Point(288, 30);
            btnSearch.Size = new Size(80, 27);
            btnSearch.Click += btnSearch_Click;

            clbFeatures.Location = new Point(400, 18);
            clbFeatures.Size = new Size(320, 52);

            grpSearch.Controls.Add(txtSearch);
            grpSearch.Controls.Add(btnSearch);
            grpSearch.Controls.Add(clbFeatures);

            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.ReadOnly = true;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            tabProducts.Controls.Add(dgvProducts);
            tabProducts.Controls.Add(grpSearch);

            // ===== LOGIN =====
            grpLogin = new GroupBox();
            lblUserName = new Label();
            txtUser = new TextBox();
            lblPassword = new Label();
            txtPass = new TextBox();
            btnLogin = new Button();
            lblLoginStatus = new Label();

            grpLogin.Text = "Đăng nhập";
            grpLogin.Size = new Size(360, 150);
            grpLogin.Location = new Point(24, 24);

            lblUserName.Text = "Tài khoản";
            lblUserName.Location = new Point(16, 34);
            txtUser.Location = new Point(100, 30);
            txtUser.Size = new Size(220, 23);

            lblPassword.Text = "Mật khẩu";
            lblPassword.Location = new Point(16, 70);
            txtPass.Location = new Point(100, 66);
            txtPass.Size = new Size(220, 23);
            txtPass.UseSystemPasswordChar = true;

            btnLogin.Text = "Đăng nhập";
            btnLogin.Location = new Point(100, 104);
            btnLogin.Size = new Size(100, 28);
            btnLogin.Click += btnLogin_Click;

            lblLoginStatus.AutoSize = true;
            lblLoginStatus.ForeColor = Color.DarkRed;
            lblLoginStatus.Location = new Point(210, 110);

            grpLogin.Controls.Add(lblUserName);
            grpLogin.Controls.Add(txtUser);
            grpLogin.Controls.Add(lblPassword);
            grpLogin.Controls.Add(txtPass);
            grpLogin.Controls.Add(btnLogin);
            grpLogin.Controls.Add(lblLoginStatus);

            tabLogin.Controls.Add(grpLogin);

            // ===== FORM =====
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Text = "Depot Manager";
            StartPosition = FormStartPosition.CenterScreen;
            Load += Form1_Load;

            Controls.Add(tabMain);
            Controls.Add(navPanel);
            Controls.Add(headerPanel);
        }
    }
}
