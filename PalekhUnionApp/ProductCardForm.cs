using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PalekhUnionApp
{
    public class ProductCardForm : Form
    {
        private readonly DataBase _db = new DataBase();
        private readonly Product _product;
        private ComboBox cmbSizes;
        private NumericUpDown numQty;
        public CartItem SelectedCartItem { get; private set; }

        public ProductCardForm(Product product)
        {
            _product = product;
            Text = $"Карточка изделия — {product.ProductName}";
            Size = new Size(650, 390);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Font = new Font("Calibri", 10);
            BackColor = Color.White;

            var pic = new PictureBox
            {
                Bounds = new Rectangle(20, 20, 230, 230),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };
            if (!string.IsNullOrEmpty(product.ImagePath) && File.Exists(product.ImagePath))
                pic.Image = Image.FromFile(product.ImagePath);
            else
            {
                var lblNoImg = new Label
                {
                    Text = "Нет изображения",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Bounds = pic.Bounds,
                    BackColor = Color.FromArgb(240, 240, 240),
                    BorderStyle = BorderStyle.FixedSingle
                };
                Controls.Add(lblNoImg);
                pic.Visible = false;
            }

            var lblName = new Label { Text = product.ProductName, Font = new Font("Calibri", 14, FontStyle.Bold), Bounds = new Rectangle(270, 20, 350, 30) };
            var lblManuf = new Label { Text = $"Автор / производитель: {product.Manufacturer}", Bounds = new Rectangle(270, 55, 350, 22) };
            var lblCat = new Label { Text = $"Категория: {product.CategoryName} / {product.SubcategoryName}", Bounds = new Rectangle(270, 80, 350, 22) };
            var lblComp = new Label { Text = $"Состав / материалы: {product.Composition}", Bounds = new Rectangle(270, 105, 350, 34) };
            var lblDesc = new Label { Text = $"Описание: {product.Description}", Bounds = new Rectangle(270, 142, 350, 38) };
            var lblPrice = new Label { Text = $"Цена: {product.Price:N2} руб.", Font = new Font("Calibri", 13, FontStyle.Bold), Bounds = new Rectangle(270, 185, 300, 26) };

            var lblSize = new Label { Text = "Размер / формат:", Bounds = new Rectangle(270, 220, 120, 22) };
            cmbSizes = new ComboBox { Bounds = new Rectangle(270, 244, 320, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            var available = _db.GetProductItems(product.ProductId, true);
            foreach (var item in available) cmbSizes.Items.Add(item);
            if (cmbSizes.Items.Count > 0) cmbSizes.SelectedIndex = 0;

            var lblQty = new Label { Text = "Количество:", Bounds = new Rectangle(270, 280, 90, 22) };
            numQty = new NumericUpDown { Bounds = new Rectangle(365, 278, 80, 26), Minimum = 1, Maximum = 999, Value = 1 };

            var btnAdd = new Button
            {
                Text = "Добавить в заказ",
                Bounds = new Rectangle(270, 315, 165, 34),
                BackColor = Color.FromArgb(62, 125, 88),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = cmbSizes.Items.Count > 0
            };
            btnAdd.Click += BtnAdd_Click;

            var btnClose = new Button { Text = "Закрыть", Bounds = new Rectangle(450, 315, 110, 34) };
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { pic, lblName, lblManuf, lblCat, lblComp, lblDesc, lblPrice, lblSize, cmbSizes, lblQty, numQty, btnAdd, btnClose });
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!(cmbSizes.SelectedItem is ProductItem selected))
            {
                MessageBox.Show("Нет доступных размеров для заказа.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int qty = (int)numQty.Value;
            if (qty > selected.Quantity)
            {
                MessageBox.Show($"Недостаточно остатка. Доступно: {selected.Quantity} шт.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedCartItem = new CartItem
            {
                ProductItemId = selected.ProductItemId,
                ProductName = _product.ProductName,
                SizeValue = selected.SizeValue,
                UnitPrice = _product.Price,
                Quantity = qty
            };
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
