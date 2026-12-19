using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PalekhUnionApp
{
    public class MainForm : Form
    {
        private readonly DataBase _db = new DataBase();
        private readonly User _currentUser;
        private readonly LoginForm _loginForm;
        private readonly List<CartItem> _cart = new List<CartItem>();

        private TextBox txtSearch;
        private ComboBox cmbCategory;
        private ComboBox cmbSort;
        private Button btnOrders;
        private Button btnCart;
        private DataGridView dgvProducts;
        private List<Product> _products = new List<Product>();

        public MainForm(User user, LoginForm loginForm)
        {
            _currentUser = user;
            _loginForm = loginForm;

            Text = "Каталог изделий и материалов — Палехский Союз Художников";
            Size = new Size(1050, 620);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Calibri", 10);
            BackColor = Color.White;

            InitializeUI();
            LoadCategories();
            LoadProducts();
            FormClosed += (s, e) => { if (!_loginForm.Visible) Application.Exit(); };
        }

        private void InitializeUI()
        {
            var topPanel = new Panel { Dock = DockStyle.Top, Height = 105, BackColor = Color.FromArgb(232, 245, 233) };

            var lblTitle = new Label
            {
                Text = "Каталог изделий и материалов",
                Font = new Font("Calibri", 16, FontStyle.Bold),
                Bounds = new Rectangle(15, 10, 420, 32)
            };

            var lblUser = new Label
            {
                Text = $"{_currentUser.FullName} ({_currentUser.RoleName})",
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(530, 14, 380, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            var btnLogout = new Button
            {
                Text = "Выход",
                Bounds = new Rectangle(925, 10, 95, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnLogout.Click += (s, e) => { _loginForm.Show(); Hide(); };

            var lblSearch = new Label { Text = "Поиск:", Bounds = new Rectangle(15, 58, 52, 24) };
            txtSearch = new TextBox { Bounds = new Rectangle(70, 55, 200, 26) };
            txtSearch.TextChanged += (s, e) => LoadProducts();

            cmbCategory = new ComboBox { Bounds = new Rectangle(285, 55, 190, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCategory.SelectedIndexChanged += (s, e) => LoadProducts();

            cmbSort = new ComboBox { Bounds = new Rectangle(490, 55, 175, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSort.Items.AddRange(new object[] { "По умолчанию", "Цена: по возрастанию", "Цена: по убыванию" });
            cmbSort.SelectedIndex = 0;
            cmbSort.SelectedIndexChanged += (s, e) => LoadProducts();

            btnCart = new Button
            {
                Text = "Корзина (0)",
                Bounds = new Rectangle(685, 53, 125, 30),
                BackColor = Color.FromArgb(62, 125, 88),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCart.Click += BtnCart_Click;

            btnOrders = new Button
            {
                Text = "Управление заказами",
                Bounds = new Rectangle(825, 53, 195, 30),
                Visible = _currentUser.RoleName == "Менеджер" || _currentUser.RoleName == "Администратор"
            };
            btnOrders.Click += (s, e) =>
            {
                using (var f = new OrdersForm(_currentUser))
                    f.ShowDialog();
                LoadProducts();
            };

            topPanel.Controls.AddRange(new Control[]
            {
                lblTitle, lblUser, btnLogout, lblSearch, txtSearch, cmbCategory, cmbSort, btnCart, btnOrders
            });

            dgvProducts = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };
            dgvProducts.CellDoubleClick += DgvProducts_CellDoubleClick;
            dgvProducts.RowPrePaint += DgvProducts_RowPrePaint;

            Controls.Add(dgvProducts);
            Controls.Add(topPanel);
        }

        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            foreach (var c in _db.GetCategories())
                cmbCategory.Items.Add(c);
            cmbCategory.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            try
            {
                string cat = cmbCategory.SelectedItem?.ToString() ?? "Все категории";
                string sort = cmbSort.SelectedItem?.ToString() ?? "По умолчанию";
                _products = _db.GetProducts(txtSearch.Text.Trim(), cat, sort);

                dgvProducts.DataSource = null;
                dgvProducts.DataSource = _products;

                if (dgvProducts.Columns["ProductId"] != null) dgvProducts.Columns["ProductId"].Visible = false;
                if (dgvProducts.Columns["ImagePath"] != null) dgvProducts.Columns["ImagePath"].Visible = false;
                if (dgvProducts.Columns["Description"] != null) dgvProducts.Columns["Description"].Visible = false;
                if (dgvProducts.Columns["Composition"] != null) dgvProducts.Columns["Composition"].Visible = false;

                dgvProducts.Columns["ProductName"].HeaderText = "Изделие / материал";
                dgvProducts.Columns["Manufacturer"].HeaderText = "Автор / производитель";
                dgvProducts.Columns["CategoryName"].HeaderText = "Категория";
                dgvProducts.Columns["SubcategoryName"].HeaderText = "Подкатегория";
                dgvProducts.Columns["Price"].HeaderText = "Цена, руб.";
                dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N2";
                dgvProducts.Columns["TotalQuantity"].HeaderText = "Остаток (шт.)";
                dgvProducts.Columns["StockText"].HeaderText = "Наличие";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки каталога: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvProducts_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _products.Count)
            {
                if (_products[e.RowIndex].TotalQuantity <= 3)
                    dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 224, 224);
                else
                    dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
            }
        }

        private void DgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var product = _products[e.RowIndex];
            using (var card = new ProductCardForm(product))
            {
                if (card.ShowDialog() == DialogResult.OK && card.SelectedCartItem != null)
                {
                    _cart.Add(card.SelectedCartItem);
                    btnCart.Text = $"Корзина ({_cart.Count})";
                }
            }
        }

        private void BtnCart_Click(object sender, EventArgs e)
        {
            using (var cartForm = new CartForm(_cart))
            {
                if (cartForm.ShowDialog() == DialogResult.OK)
                {
                    _cart.Clear();
                    btnCart.Text = "Корзина (0)";
                    LoadProducts();
                }
                else
                {
                    btnCart.Text = $"Корзина ({_cart.Count})";
                }
            }
        }
    }
}
