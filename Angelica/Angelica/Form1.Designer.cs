namespace ANGELICA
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
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtBrideName = new TextBox();
            textBox2 = new TextBox();
            txtGuest = new TextBox();
            txtVenue = new TextBox();
            txtGroomName = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            button4 = new Button();
            dtpDate = new DateTimePicker();
            txtId = new TextBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(300, 85);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(495, 289);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(52, 118);
            label1.Name = "label1";
            label1.Size = new Size(87, 17);
            label1.TabIndex = 1;
            label1.Text = "Bride Name";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(44, 166);
            label2.Name = "label2";
            label2.Size = new Size(95, 17);
            label2.TabIndex = 2;
            label2.Text = "Groom Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(60, 216);
            label3.Name = "label3";
            label3.Size = new Size(39, 17);
            label3.TabIndex = 3;
            label3.Text = "Date";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(60, 269);
            label4.Name = "label4";
            label4.Size = new Size(49, 17);
            label4.TabIndex = 4;
            label4.Text = "Venue";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(48, 319);
            label5.Name = "label5";
            label5.Size = new Size(91, 17);
            label5.TabIndex = 5;
            label5.Text = "Guest Count";
            // 
            // txtBrideName
            // 
            txtBrideName.Location = new Point(145, 117);
            txtBrideName.Name = "txtBrideName";
            txtBrideName.Size = new Size(132, 23);
            txtBrideName.TabIndex = 6;
            txtBrideName.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Times New Roman", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(379, 31);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(354, 35);
            textBox2.TabIndex = 7;
            textBox2.Text = "WEDDING BOOKING SYSTEM";
            // 
            // txtGuest
            // 
            txtGuest.Location = new Point(145, 313);
            txtGuest.Name = "txtGuest";
            txtGuest.Size = new Size(132, 23);
            txtGuest.TabIndex = 8;
            // 
            // txtVenue
            // 
            txtVenue.Location = new Point(145, 266);
            txtVenue.Name = "txtVenue";
            txtVenue.Size = new Size(132, 23);
            txtVenue.TabIndex = 9;
            // 
            // txtGroomName
            // 
            txtGroomName.Location = new Point(145, 166);
            txtGroomName.Name = "txtGroomName";
            txtGroomName.Size = new Size(132, 23);
            txtGroomName.TabIndex = 11;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(351, 392);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(79, 34);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += button1_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(487, 392);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(82, 34);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += button2_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(647, 392);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(73, 34);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // button4
            // 
            button4.Location = new Point(657, 418);
            button4.Name = "button4";
            button4.Size = new Size(27, 8);
            button4.TabIndex = 15;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(145, 216);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(123, 23);
            dtpDate.TabIndex = 17;
            dtpDate.Value = new DateTime(2025, 12, 7, 8, 44, 15, 0);
            dtpDate.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // txtId
            // 
            txtId.Location = new Point(137, 64);
            txtId.Name = "txtId";
            txtId.Size = new Size(132, 23);
            txtId.TabIndex = 19;
            txtId.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(44, 65);
            label6.Name = "label6";
            label6.Size = new Size(87, 17);
            label6.TabIndex = 18;
            label6.Text = "Bride Name";
            label6.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WEDDDING;
            ClientSize = new Size(817, 450);
            Controls.Add(txtId);
            Controls.Add(label6);
            Controls.Add(dtpDate);
            Controls.Add(button4);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtGroomName);
            Controls.Add(txtVenue);
            Controls.Add(txtGuest);
            Controls.Add(textBox2);
            Controls.Add(txtBrideName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtBrideName;
        private TextBox textBox2;
        private TextBox txtGuest;
        private TextBox txtVenue;
        private TextBox txtGroomName;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button button4;
        private DateTimePicker dtpDate;
        private TextBox txtId;
        private Label label6;
    }
}
