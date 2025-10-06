using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace _1150080004_Lab6_NguyenVuGiaBao
{
    public partial class Form1 : Form
    {
        // KHÔNG dùng target-typed new()
        private readonly Dictionary<string, decimal> _menu = new Dictionary<string, decimal>
        {
            { "Cơm chiên trứng", 35000m },
            { "Bánh mì ốp la",   30000m },
            { "Coca",            15000m },
            { "Lipton",          12000m },
            { "Ốc rang muối",    70000m },
            { "Khoai tây chiên", 25000m },
            { "7 up",            15000m },
            { "Cam",             10000m },
            { "Mỳ xào hải sản",  60000m },
            { "Cá viên chiên",   20000m },
            { "Pepsi",           15000m },
            { "Cafe",            20000m },
            { "Burger bò nướng", 45000m },
            { "Đùi gà rán",      40000m },
            { "Bún bò Huế",      40000m },
        };

        public Form1()
        {
            InitializeComponent();
            BuildMenuButtons();
            BuildGrid();

            // Không dùng range + interpolated inits lạ – C# 7.3 vẫn OK với interpolated string
            var tables = Enumerable.Range(1, 10).Select(i => string.Format("Bàn {0:00}", i)).ToArray();
            cmbTable.Items.AddRange(tables);
            cmbTable.SelectedIndex = 0;
        }

        private void BuildMenuButtons()
        {
            int x = 12, y = 70;
            int w = 130, h = 32;
            int pad = 8;
            int count = 0;

            foreach (var kv in _menu)
            {
                var btn = new Button();
                btn.Text = kv.Key;
                btn.Width = w;
                btn.Height = h;
                btn.Left = x + (count % 4) * (w + pad);
                btn.Top = y + (count / 4) * (h + pad);
                btn.Tag = kv; // Tag lưu KeyValuePair<string, decimal>

                btn.Click += (s, e) =>
                {
                    var b = (Button)s;
                    var pair = (KeyValuePair<string, decimal>)b.Tag;
                    AddOrIncrementItem(pair.Key, pair.Value);
                };

                this.Controls.Add(btn);
                count++;
            }
        }

        private void BuildGrid()
        {
            dgvOrder.AllowUserToAddRows = false;
            dgvOrder.AllowUserToResizeRows = false;
            dgvOrder.RowHeadersVisible = false;
            dgvOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrder.MultiSelect = false;
            dgvOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrder.Columns.Clear();
            dgvOrder.Columns.Add("Item", "Món");
            dgvOrder.Columns.Add("Qty", "SL");
            dgvOrder.Columns.Add("Price", "Giá");
            dgvOrder.Columns.Add("Total", "Thành tiền");
        }

        private void AddOrIncrementItem(string name, decimal price)
        {
            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                var cellName = row.Cells[0].Value == null ? null : row.Cells[0].Value.ToString();
                if (cellName == name)
                {
                    int qty = 0;
                    if (row.Cells[1].Value != null)
                        int.TryParse(row.Cells[1].Value.ToString(), out qty);
                    qty++;
                    row.Cells[1].Value = qty;
                    row.Cells[3].Value = (qty * price).ToString("n0", CultureInfo.InvariantCulture);
                    UpdateGrandTotal();
                    return;
                }
            }

            dgvOrder.Rows.Add(
                name,
                1,
                price.ToString("n0", CultureInfo.InvariantCulture),
                price.ToString("n0", CultureInfo.InvariantCulture)
            );
            UpdateGrandTotal();
        }

        private void UpdateGrandTotal()
        {
            decimal sum = 0m;
            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                if (row.Cells[3].Value != null)
                {
                    // Bỏ dấu phẩy trước khi parse
                    var s = row.Cells[3].Value.ToString().Replace(",", "");
                    decimal val;
                    if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out val))
                        sum += val;
                }
            }
            lblTotal.Text = string.Format("Tổng: {0:n0} đ", sum);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrder.SelectedRows.Count > 0)
            {
                dgvOrder.Rows.RemoveAt(dgvOrder.SelectedRows[0].Index);
                UpdateGrandTotal();
            }
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrder.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có món nào trong đơn.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var table = cmbTable.SelectedItem == null ? "Bàn ?" : cmbTable.SelectedItem.ToString();
            var time = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "FastFoodOrders"
            );
            Directory.CreateDirectory(dir);
            var file = Path.Combine(dir, string.Format("{0}_{1}.txt", time, table.Replace(' ', '_')));

            // KHÔNG dùng "using var", dùng using (...) { } truyền thống
            using (var sw = new StreamWriter(file))
            {
                sw.WriteLine("Quán ăn nhanh Hưng Thịnh");
                sw.WriteLine("Bàn: " + table);
                sw.WriteLine("Thời gian: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                sw.WriteLine(new string('-', 40));

                foreach (DataGridViewRow row in dgvOrder.Rows)
                {
                    var item = row.Cells[0].Value == null ? "" : row.Cells[0].Value.ToString();
                    var qty = row.Cells[1].Value == null ? "0" : row.Cells[1].Value.ToString();
                    var price = row.Cells[2].Value == null ? "0" : row.Cells[2].Value.ToString();
                    var total = row.Cells[3].Value == null ? "0" : row.Cells[3].Value.ToString();
                    sw.WriteLine(string.Format("{0} x{1} - {2}đ -> {3}đ", item, qty, price, total));
                }

                sw.WriteLine(new string('-', 40));
                sw.WriteLine(lblTotal.Text);
            }

            MessageBox.Show("Đã lưu order cho " + table + "!\nFile: " + file,
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }

}
