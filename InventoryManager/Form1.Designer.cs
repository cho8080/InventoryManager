namespace InventoryManager
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            saveFileDialog1 = new SaveFileDialog();
            btnLoad = new Button();
            dgvItems = new DataGridView();
            textBox1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtCode = new TextBox();
            txtName = new TextBox();
            txtCategory = new TextBox();
            txtPrice = new TextBox();
            btnAdd = new Button();
            label5 = new Label();
            txtQty = new TextBox();
            btnIn = new Button();
            btnOut = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(431, 56);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(142, 23);
            btnLoad.TabIndex = 0;
            btnLoad.Text = "조회";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // dgvItems
            // 
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Location = new Point(202, 259);
            dgvItems.Name = "dgvItems";
            dgvItems.Size = new Size(371, 137);
            dgvItems.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(207, 56);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(195, 23);
            textBox1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(166, 117);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 3;
            label1.Text = "품목코드";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(166, 148);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 4;
            label2.Text = "품목이름";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(166, 181);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 5;
            label3.Text = "분류번호";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(176, 213);
            label4.Name = "label4";
            label4.Size = new Size(31, 15);
            label4.TabIndex = 6;
            label4.Text = "단가";
            // 
            // txtCode
            // 
            txtCode.Location = new Point(271, 114);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(100, 23);
            txtCode.TabIndex = 7;
            // 
            // txtName
            // 
            txtName.Location = new Point(271, 148);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 8;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(271, 181);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(100, 23);
            txtCategory.TabIndex = 9;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(271, 210);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(100, 23);
            txtPrice.TabIndex = 10;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(397, 213);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "등록";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(408, 116);
            label5.Name = "label5";
            label5.Size = new Size(31, 15);
            label5.TabIndex = 12;
            label5.Text = "수량";
            // 
            // txtQty
            // 
            txtQty.Location = new Point(462, 113);
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(100, 23);
            txtQty.TabIndex = 13;
            // 
            // btnIn
            // 
            btnIn.Location = new Point(581, 113);
            btnIn.Name = "btnIn";
            btnIn.Size = new Size(75, 23);
            btnIn.TabIndex = 14;
            btnIn.Text = "입고";
            btnIn.UseVisualStyleBackColor = true;
            btnIn.Click += btnIn_Click;
            // 
            // btnOut
            // 
            btnOut.Location = new Point(581, 148);
            btnOut.Name = "btnOut";
            btnOut.Size = new Size(75, 23);
            btnOut.TabIndex = 15;
            btnOut.Text = "출고";
            btnOut.UseVisualStyleBackColor = true;
            btnOut.Click += btnOut_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnOut);
            Controls.Add(btnIn);
            Controls.Add(txtQty);
            Controls.Add(label5);
            Controls.Add(btnAdd);
            Controls.Add(txtPrice);
            Controls.Add(txtCategory);
            Controls.Add(txtName);
            Controls.Add(txtCode);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(dgvItems);
            Controls.Add(btnLoad);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private SaveFileDialog saveFileDialog1;
        private Button btnLoad;
        private DataGridView dgvItems;
        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtCode;
        private TextBox txtName;
        private TextBox txtCategory;
        private TextBox txtPrice;
        private Button btnAdd;
        private Label label5;
        private TextBox txtQty;
        private Button btnIn;
        private Button btnOut;
    }
}
