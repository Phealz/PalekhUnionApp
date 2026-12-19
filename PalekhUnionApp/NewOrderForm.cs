using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PalekhUnionApp
{
    public class NewOrderForm : Form
    {
        private readonly DataBase _db = new DataBase();
        private readonly List<CartItem> _items = new List<CartItem>();
        private DateTimePicker dtpDate;
        private ComboBox cmbClient, cmbProduct, cmbSize;
        private NumericUpDown numQty;
        private DataGridView dgv;
        private Label lblTotal;
        private List<Product> _products;

        public NewOrderForm()
        {
            Text = "Новый заказ";
            Size = new Size(760, 440);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Calibri", 10);
            BackColor = Color.White;

            dtpDate = new DateTimePicker { Bounds = new Rectangle(15, 20, 220, 26), Value = DateTime.Today };
            cmbClient = new ComboBox { Bounds = new Rectangle(15, 58, 220, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var c in _db.GetClients()) cmbClient.Items.Add(c);
            if (cmbClient.Items.Count > 0) cmbClient.SelectedIndex = 0;

            _products = _db.GetProducts();
            cmbProduct = new ComboBox { Bounds = new Rectangle(15, 96, 220, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var p in _products) cmbProduct.Items.Add(p.ProductName);
            cmbProduct.SelectedIndexChanged += (s, e) => LoadSizes();

            cmbSize = new ComboBox { Bounds = new Rectangle(15, 134, 220, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            numQty = new NumericUpDown { Bounds = new Rectangle(15, 172, 100, 26), Minimum = 1, Maximum = 999, Value = 1 };

            var btnAddPos = new Button { Text = "Добавить позицию", Bounds = new Rectangle(15, 210, 160, 30) };
            btnAddPos.Click += BtnAddPos_Click;

            lblTotal = new Label { Text = "Итого: 0,00 руб.", Font = new Font("Calibri", 11, FontStyle.Bold), Bounds = new Rectangle(15, 260, 220, 26) };

            var btnSave = new Button { Text = "Сохранить", Bounds = new Rectangle(15, 310, 120, 34), BackColor = Color.FromArgb(62, 125, 88), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button { Text = "Отмена", Bounds = new Rectangle(15, 355, 120, 32) };
            btnCancel.Click += (s, e) => Close();

            dgv = new DataGridView
            {
                Bounds = new Rectangle(260, 20, 470, 365),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };

            Controls.AddRange(new Control[] { dtpDate, cmbClient, cmbProduct, cmbSize, numQty, btnAddPos, lblTotal, btnSave, btnCancel, dgv });
            if (cmbProduct.Items.Count > 0) cmbProduct.SelectedIndex = 0;
        }

        private void LoadSizes()
        {
            cmbSize.Items.Clear();
            if (cmbProduct.SelectedIndex < 0) return;
            var prod = _products[cmbProduct.SelectedIndex];
            foreach (var pi in _db.GetProductItems(prod.ProductId, true))
                cmbSize.Items.Add(pi);
            if (cmbSize.Items.Count > 0) cmbSize.SelectedIndex = 0;
        }

        private void BtnAddPos_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex < 0 || !(cmbSize.SelectedItem is ProductItem pi)) return;
            var prod = _products[cmbProduct.SelectedIndex];
            int qty = (int)numQty.Value;
            if (qty > pi.Quantity)
            {
                MessageBox.Show($"Доступно только {pi.Quantity} шт.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _items.Add(new CartItem { ProductItemId = pi.ProductItemId, ProductName = prod.ProductName, SizeValue = pi.SizeValue, UnitPrice = prod.Price, Quantity = qty });
            dgv.DataSource = null;
            dgv.DataSource = _items.ToList();
            if (dgv.Columns["ProductItemId"] != null) dgv.Columns["ProductItemId"].Visible = false;
            lblTotal.Text = $"Итого: {_items.Sum(x => x.Sum):N2} руб.";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (_items.Count == 0 || !(cmbClient.SelectedItem is Client client))
            {
                MessageBox.Show("Добавьте хотя бы одну позицию и выберите клиента.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _db.AddOrder(dtpDate.Value, client.ClientId, _items);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }
    }
}
