using System;
using System.Collections.Generic;
using System.ComponentModel; // BindingList
using System.Linq;
using System.Windows.Forms;

namespace Depot_Manager
{
    public partial class Form1 : Form
    {
        private bool _signedIn = false;
        private string _currentUser = "";

        private BindingList<Product> _products = new();
        private BindingList<Product> _view = new();

        public Form1()
        {
            InitializeComponent();
        }

        // ===== Form Load =====
        private void Form1_Load(object? sender, EventArgs e)
        {
            // canh phải nhãn user
            lblUser.Left = ClientSize.Width - lblUser.Width - 16;

            SeedProducts();
            BindProducts(_products);
            PrepareFeatureOptions();
            UpdateAuthUI(false);
        }

        // ====== DATA DEMO ======
        private void SeedProducts()
        {
            _products = new BindingList<Product>(new List<Product>
            {
                new Product{ Id=1, Sku="SP001", Name="Bánh quy bơ", Uom="hộp",  MinQty=5 },
                new Product{ Id=2, Sku="SP002", Name="Mì gói Hảo Hảo", Uom="thùng", MinQty=10 },
                new Product{ Id=3, Sku="SP003", Name="Sữa tươi Vinamilk", Uom="lốc",  MinQty=8 },
                new Product{ Id=4, Sku="AA-04", Name="Áo mưa tiện lợi", Uom="cái",  MinQty=20 },
                new Product{ Id=5, Sku="KM-105", Name="Kẹo mềm trái cây", Uom="gói",  MinQty=15 },
            });
        }

        private void BindProducts(IEnumerable<Product> src)
        {
            _view = new BindingList<Product>(src.ToList());
            dgvProducts.DataSource = _view;
        }

        private void PrepareFeatureOptions()
        {
            clbFeatures.Items.Clear();
            clbFeatures.Items.Add("Tìm theo SKU", true);            // 0
            clbFeatures.Items.Add("Tìm theo Tên", true);            // 1
            clbFeatures.Items.Add("Chứa từ khóa", true);            // 2 (false = khớp chính xác)
            clbFeatures.Items.Add("Phân biệt hoa/thường", false);   // 3
        }

        // ====== SEARCH ======
        private void btnSearch_Click(object? sender, EventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            var key = (txtSearch.Text ?? "").Trim();
            if (string.IsNullOrEmpty(key))
            {
                BindProducts(_products);
                return;
            }

            bool filterSku = clbFeatures.GetItemChecked(0);
            bool filterName = clbFeatures.GetItemChecked(1);
            bool contains = clbFeatures.GetItemChecked(2);
            bool caseSensitive = clbFeatures.GetItemChecked(3);

            IEnumerable<Product> src = _products;

            if (!caseSensitive) key = key.ToLowerInvariant();

            bool Match(string? s)
            {
                if (string.IsNullOrEmpty(s)) return false;
                var text = caseSensitive ? s : s.ToLowerInvariant();
                return contains ? text.Contains(key) : text.Equals(key);
            }

            src = src.Where(p =>
                (filterSku && Match(p.Sku)) ||
                (filterName && Match(p.Name)));

            BindProducts(src);
        }

        // ====== AUTH ======
        private void btnLogin_Click(object? sender, EventArgs e)
        {
            var user = (txtUser.Text ?? "").Trim();
            var pass = (txtPass.Text ?? "").Trim();

            // DEMO
            if (user == "admin" && pass == "123456")
            {
                _signedIn = true;
                _currentUser = user;
                lblLoginStatus.Text = "";
                MessageBox.Show("Đăng nhập thành công!", "Login");
                UpdateAuthUI(true);
                tabMain.SelectedTab = tabProducts;
            }
            else
            {
                lblLoginStatus.Text = "Sai tài khoản hoặc mật khẩu";
            }
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            _signedIn = false;
            _currentUser = "";
            UpdateAuthUI(false);
            tabMain.SelectedTab = tabHome;
        }

        private void UpdateAuthUI(bool signedIn)
        {
            btnLogout.Enabled = signedIn;
            btnDocs.Enabled = signedIn;
            btnReports.Enabled = signedIn;
            lblUser.Text = signedIn ? $"Xin chào, {_currentUser}" : "Chưa đăng nhập";
        }

        // ====== NAV ======
        private void btnHome_Click(object? sender, EventArgs e) => tabMain.SelectedTab = tabHome;
        private void btnProducts_Click(object? sender, EventArgs e) => tabMain.SelectedTab = tabProducts;
        private void btnDocs_Click(object? sender, EventArgs e)
        {
            if (!_signedIn) { MessageBox.Show("Vui lòng đăng nhập!"); tabMain.SelectedTab = tabLogin; return; }
            MessageBox.Show("Đi tới chức năng Phiếu kho (đang phát triển).");
        }
        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (!_signedIn) { MessageBox.Show("Vui lòng đăng nhập!"); tabMain.SelectedTab = tabLogin; return; }
            MessageBox.Show("Đi tới chức năng Báo cáo (đang phát triển).");
        }
    }

    // ===== MODEL =====
    public class Product
    {
        public int Id { get; set; }
        public string Sku { get; set; } = "";
        public string Name { get; set; } = "";
        public string Uom { get; set; } = "pcs";
        public decimal MinQty { get; set; } = 0;
    }
}
