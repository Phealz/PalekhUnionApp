using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PalekhUnionApp
{
    public class OrdersForm : Form
    {
        private readonly DataBase _db = new DataBase();
        private readonly User _currentUser;
        private readonly bool _isAdmin;
        private DataGridView dgvOrders;
        private DataGridView dgvItems;
        private DateTimePicker dtpDate;
        private List<Order> _orders = new List<Order>();
        private List<OrderItem> _items = new List<OrderItem>();

        public OrdersForm(User user)
        {
            _currentUser = user;
            _isAdmin = user.RoleName == "Администратор";

            Text = "Управление заказами";
            Size = new Size(980, 560);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Calibri", 10);
            BackColor = Color.White;

            dgvOrders = new DataGridView
            {
                Bounds = new Rectangle(15, 15, 450, 420),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            dgvOrders.SelectionChanged += (s, e) => LoadOrderItems();

            dgvItems = new DataGridView
            {
                Bounds = new Rectangle(480, 55, 465, 340),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };

            var lblItems = new Label { Text = "Состав выбранного заказа:", Font = new Font("Calibri", 11, FontStyle.Bold), Bounds = new Rectangle(480, 20, 250, 24) };

            var btnAdd = new Button { Text = "Добавить заказ", Bounds = new Rectangle(15, 450, 140, 34), BackColor = Color.FromArgb(62, 125, 88), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAdd.Click += (s, e) =>
            {
                using (var f = new NewOrderForm())
                    if (f.ShowDialog() == DialogResult.OK) LoadOrders();
            };

            var btnDelete = new Button { Text = "Удалить заказ", Bounds = new Rectangle(165, 450, 140, 34) };
            btnDelete.Click += BtnDeleteOrder_Click;

            dtpDate = new DateTimePicker { Bounds = new Rectangle(480, 408, 160, 26), Visible = _isAdmin };
            var btnSaveDate = new Button { Text = "Сохранить дату", Bounds = new Rectangle(650, 405, 140, 30), Visible = _isAdmin };
            btnSaveDate.Click += BtnSaveDate_Click;

            var btnDelItem = new Button { Text = "Удалить позицию", Bounds = new Rectangle(800, 405, 145, 30), Visible = _isAdmin };
            btnDelItem.Click += BtnDeleteItem_Click;

            var btnClose = new Button { Text = "Закрыть", Bounds = new Rectangle(830, 450, 115, 34) };
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { dgvOrders, lblItems, dgvItems, btnAdd, btnDelete, dtpDate, btnSaveDate, btnDelItem, btnClose });
            LoadOrders();
        }

        private void LoadOrders()
        {
            _orders = _db.GetOrders();
            dgvOrders.DataSource = null;
            dgvOrders.DataSource = _orders;
            if (dgvOrders.Columns["OrderId"] != null) dgvOrders.Columns["OrderId"].Visible = false;
            if (dgvOrders.Columns["ClientId"] != null) dgvOrders.Columns["ClientId"].Visible = false;
            dgvOrders.Columns["OrderNumber"].HeaderText = "Номер";
            dgvOrders.Columns["OrderDate"].HeaderText = "Дата";
            dgvOrders.Columns["ClientName"].HeaderText = "Клиент";
            dgvOrders.Columns["TotalSum"].HeaderText = "Сумма";
            dgvOrders.Columns["TotalSum"].DefaultCellStyle.Format = "N2";
            LoadOrderItems();
        }

        private void LoadOrderItems()
        {
            if (dgvOrders.CurrentRow == null || dgvOrders.CurrentRow.Index >= _orders.Count)
            {
                dgvItems.DataSource = null;
                return;
            }
            var order = _orders[dgvOrders.CurrentRow.Index];
            dtpDate.Value = order.OrderDate;
            _items = _db.GetOrderItems(order.OrderId);
            dgvItems.DataSource = null;
            dgvItems.DataSource = _items;
            if (dgvItems.Columns["OrderItemId"] != null) dgvItems.Columns["OrderItemId"].Visible = false;
            if (dgvItems.Columns["OrderId"] != null) dgvItems.Columns["OrderId"].Visible = false;
            if (dgvItems.Columns["ProductItemId"] != null) dgvItems.Columns["ProductItemId"].Visible = false;
            if (dgvItems.Columns["Manufacturer"] != null) dgvItems.Columns["Manufacturer"].Visible = false;
            dgvItems.Columns["ProductName"].HeaderText = "Изделие";
            dgvItems.Columns["SizeValue"].HeaderText = "Размер";
            dgvItems.Columns["Quantity"].HeaderText = "Кол-во";
            dgvItems.Columns["UnitPrice"].HeaderText = "Цена";
            dgvItems.Columns["Sum"].HeaderText = "Сумма";
        }

        private void BtnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;
            var order = _orders[dgvOrders.CurrentRow.Index];
            if (MessageBox.Show($"Удалить заказ {order.OrderNumber} и восстановить остатки?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _db.DeleteOrder(order.OrderId);
                    LoadOrders();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        private void BtnSaveDate_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null) return;
            var order = _orders[dgvOrders.CurrentRow.Index];
            _db.UpdateOrderDate(order.OrderId, dtpDate.Value);
            MessageBox.Show("Дата заказа обновлена.", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadOrders();
        }

        private void BtnDeleteItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null) return;
            var item = _items[dgvItems.CurrentRow.Index];
            if (MessageBox.Show($"Удалить позицию «{item.ProductName}» из заказа и вернуть остаток?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _db.DeleteOrderItem(item.OrderItemId);
                LoadOrders();
            }
        }
    }
}
