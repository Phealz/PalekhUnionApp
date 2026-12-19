using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PalekhUnionApp
{
    public class CartForm : Form
    {
        private readonly DataBase _db = new DataBase();
        private readonly List<CartItem> _cart;
        private DataGridView dgv;
        private ComboBox cmbClient;
        private Label lblTotal;

        public CartForm(List<CartItem> cart)
        {
            _cart = cart;
            Text = "Корзина — оформление заказа";
            Size = new Size(700, 420);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Calibri", 10);
            BackColor = Color.White;

            dgv = new DataGridView
            {
                Bounds = new Rectangle(15, 15, 650, 230),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };

            lblTotal = new Label { Font = new Font("Calibri", 12, FontStyle.Bold), Bounds = new Rectangle(15, 260, 300, 26) };

            var lblClient = new Label { Text = "Клиент:", Bounds = new Rectangle(15, 300, 60, 24) };
            cmbClient = new ComboBox { Bounds = new Rectangle(80, 297, 300, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var c in _db.GetClients()) cmbClient.Items.Add(c);
            if (cmbClient.Items.Count > 0) cmbClient.SelectedIndex = 0;

            var btnRemove = new Button { Text = "Удалить позицию", Bounds = new Rectangle(15, 338, 150, 32) };
            btnRemove.Click += (s, e) =>
            {
                if (dgv.CurrentRow != null)
                {
                    _cart.RemoveAt(dgv.CurrentRow.Index);
                    RefreshGrid();
                }
            };

            var btnCheckout = new Button
            {
                Text = "Оформить заказ",
                Bounds = new Rectangle(390, 338, 145, 32),
                BackColor = Color.FromArgb(62, 125, 88),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCheckout.Click += BtnCheckout_Click;

            var btnCancel = new Button { Text = "Отмена", Bounds = new Rectangle(550, 338, 115, 32) };
            btnCancel.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { dgv, lblTotal, lblClient, cmbClient, btnRemove, btnCheckout, btnCancel });
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgv.DataSource = null;
            dgv.DataSource = _cart.ToList();
            if (dgv.Columns["ProductItemId"] != null) dgv.Columns["ProductItemId"].Visible = false;
            if (dgv.Columns["ProductName"] != null) dgv.Columns["ProductName"].HeaderText = "Изделие";
            if (dgv.Columns["SizeValue"] != null) dgv.Columns["SizeValue"].HeaderText = "Размер";
            if (dgv.Columns["UnitPrice"] != null) dgv.Columns["UnitPrice"].HeaderText = "Цена";
            if (dgv.Columns["Quantity"] != null) dgv.Columns["Quantity"].HeaderText = "Кол-во";
            if (dgv.Columns["Sum"] != null) dgv.Columns["Sum"].HeaderText = "Сумма";
            lblTotal.Text = $"Итого: {_cart.Sum(x => x.Sum):N2} руб.";
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Корзина пуста. Добавьте товары.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!(cmbClient.SelectedItem is Client client))
            {
                MessageBox.Show("Выберите клиента.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _db.AddOrder(DateTime.Today, client.ClientId, _cart);
                MessageBox.Show("Заказ успешно оформлен!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при оформлении заказа:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
