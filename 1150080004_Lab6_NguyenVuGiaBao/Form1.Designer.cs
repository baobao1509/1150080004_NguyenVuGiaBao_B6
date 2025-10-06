namespace _1150080004_Lab6_NguyenVuGiaBao
{
        partial class Form1
        {
            private System.ComponentModel.IContainer components = null;

            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null))
                    components.Dispose();
                base.Dispose(disposing);
            }

            #region Windows Form Designer generated code
            private void InitializeComponent()
            {
                this.labelTitle = new System.Windows.Forms.Label();
                this.dgvOrder = new System.Windows.Forms.DataGridView();
                this.btnDelete = new System.Windows.Forms.Button();
                this.btnOrder = new System.Windows.Forms.Button();
                this.cmbTable = new System.Windows.Forms.ComboBox();
                this.label1 = new System.Windows.Forms.Label();
                this.lblTotal = new System.Windows.Forms.Label();
                ((System.ComponentModel.ISupportInitialize)(this.dgvOrder)).BeginInit();
                this.SuspendLayout();
                // 
                // labelTitle
                // 
                this.labelTitle.AutoSize = true;
                this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
                this.labelTitle.ForeColor = System.Drawing.Color.White;
                this.labelTitle.BackColor = System.Drawing.Color.ForestGreen;
                this.labelTitle.Location = new System.Drawing.Point(12, 9);
                this.labelTitle.Name = "labelTitle";
                this.labelTitle.Size = new System.Drawing.Size(315, 30);
                this.labelTitle.TabIndex = 0;
                this.labelTitle.Text = "Quán ăn nhanh Hưng Thịnh";
                // 
                // dgvOrder
                // 
                this.dgvOrder.Location = new System.Drawing.Point(12, 240);
                this.dgvOrder.Name = "dgvOrder";
                this.dgvOrder.Size = new System.Drawing.Size(760, 300);
                this.dgvOrder.TabIndex = 1;
                // 
                // btnDelete
                // 
                this.btnDelete.Location = new System.Drawing.Point(12, 200);
                this.btnDelete.Name = "btnDelete";
                this.btnDelete.Size = new System.Drawing.Size(75, 28);
                this.btnDelete.TabIndex = 2;
                this.btnDelete.Text = "Xóa";
                this.btnDelete.UseVisualStyleBackColor = true;
                this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
                // 
                // btnOrder
                // 
                this.btnOrder.Location = new System.Drawing.Point(697, 200);
                this.btnOrder.Name = "btnOrder";
                this.btnOrder.Size = new System.Drawing.Size(75, 28);
                this.btnOrder.TabIndex = 3;
                this.btnOrder.Text = "Order";
                this.btnOrder.UseVisualStyleBackColor = true;
                this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
                // 
                // cmbTable
                //
                this.cmbTable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cmbTable.FormattingEnabled = true;
                this.cmbTable.Location = new System.Drawing.Point(324, 203);
                this.cmbTable.Name = "cmbTable";
                this.cmbTable.Size = new System.Drawing.Size(121, 23);
                this.cmbTable.TabIndex = 4;
                // 
                // label1
                // 
                this.label1.AutoSize = true;
                this.label1.Location = new System.Drawing.Point(262, 207);
                this.label1.Name = "label1";
                this.label1.Size = new System.Drawing.Size(56, 15);
                this.label1.TabIndex = 5;
                this.label1.Text = "Chọn bàn:";
                // 
                // lblTotal
                // 
                this.lblTotal.AutoSize = true;
                this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                this.lblTotal.Location = new System.Drawing.Point(600, 9);
                this.lblTotal.Name = "lblTotal";
                this.lblTotal.Size = new System.Drawing.Size(74, 19);
                this.lblTotal.TabIndex = 6;
                this.lblTotal.Text = "Tổng: 0 đ";
                // 
                // Form1
                // 
                this.ClientSize = new System.Drawing.Size(784, 561);
                this.Controls.Add(this.lblTotal);
                this.Controls.Add(this.label1);
                this.Controls.Add(this.cmbTable);
                this.Controls.Add(this.btnOrder);
                this.Controls.Add(this.btnDelete);
                this.Controls.Add(this.dgvOrder);
                this.Controls.Add(this.labelTitle);
                this.Name = "Form1";
                this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
                this.Text = "Quán ăn nhanh Hưng Thịnh";
                ((System.ComponentModel.ISupportInitialize)(this.dgvOrder)).EndInit();
                this.ResumeLayout(false);
                this.PerformLayout();
            }
            #endregion

            private System.Windows.Forms.Label labelTitle;
            private System.Windows.Forms.DataGridView dgvOrder;
            private System.Windows.Forms.Button btnDelete;
            private System.Windows.Forms.Button btnOrder;
            private System.Windows.Forms.ComboBox cmbTable;
            private System.Windows.Forms.Label label1;
            private System.Windows.Forms.Label lblTotal;
        }
    }

