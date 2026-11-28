namespace WinFormsApp22k
{
    partial class form1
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
            components = new System.ComponentModel.Container();
            picaqua = new PictureBox();
            txtName = new TextBox();
            imageList1 = new ImageList(components);
            label1 = new Label();
            label2 = new Label();
            lblName = new Label();
            lblAddress = new Label();
            lblJugType = new Label();
            btnorder = new Button();
            colorDialog1 = new ColorDialog();
            cmbJugType = new ComboBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            cmbBarangay = new ComboBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)picaqua).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // picaqua
            // 
            picaqua.BackColor = Color.Transparent;
            picaqua.BackgroundImage = Properties.Resources._4a42a49ff529affb58ea29837c839979;
            picaqua.BackgroundImageLayout = ImageLayout.Center;
            picaqua.Location = new Point(235, 127);
            picaqua.Name = "picaqua";
            picaqua.Size = new Size(551, 493);
            picaqua.TabIndex = 0;
            picaqua.TabStop = false;
            picaqua.Click += picaqua_Click;
            // 
            // txtName
            // 
            txtName.BackColor = SystemColors.Window;
            txtName.BorderStyle = BorderStyle.None;
            txtName.Location = new Point(322, 296);
            txtName.Name = "txtName";
            txtName.Size = new Size(362, 20);
            txtName.TabIndex = 1;
            txtName.TextChanged += textBox1_TextChanged;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(113, 240);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 4;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.LightSkyBlue;
            label2.Font = new Font("Bahnschrift", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(397, 187);
            label2.Name = "label2";
            label2.Size = new Size(225, 45);
            label2.TabIndex = 6;
            label2.Text = "AQUATRACK";
            label2.Click += label2_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.BackColor = Color.LightSkyBlue;
            lblName.Font = new Font("Microsoft Tai Le", 10.8F);
            lblName.ForeColor = Color.MidnightBlue;
            lblName.Location = new Point(322, 273);
            lblName.Name = "lblName";
            lblName.Size = new Size(61, 23);
            lblName.TabIndex = 8;
            lblName.Text = "Name:";
            lblName.Click += label3_Click;
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.BackColor = Color.LightSkyBlue;
            lblAddress.Font = new Font("Microsoft Tai Le", 10.8F);
            lblAddress.ForeColor = Color.MidnightBlue;
            lblAddress.Location = new Point(322, 336);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(79, 23);
            lblAddress.TabIndex = 9;
            lblAddress.Text = "Address:";
            lblAddress.Click += label4_Click;
            // 
            // lblJugType
            // 
            lblJugType.AutoSize = true;
            lblJugType.BackColor = Color.LightSkyBlue;
            lblJugType.Font = new Font("Microsoft Tai Le", 10.8F);
            lblJugType.ForeColor = Color.MidnightBlue;
            lblJugType.Location = new Point(321, 409);
            lblJugType.Name = "lblJugType";
            lblJugType.Size = new Size(90, 23);
            lblJugType.TabIndex = 10;
            lblJugType.Text = "Container:";
            lblJugType.Click += label5_Click;
            // 
            // btnorder
            // 
            btnorder.BackColor = Color.Navy;
            btnorder.BackgroundImageLayout = ImageLayout.None;
            btnorder.FlatStyle = FlatStyle.Flat;
            btnorder.Font = new Font("Microsoft Tai Le", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnorder.ForeColor = Color.White;
            btnorder.Location = new Point(447, 512);
            btnorder.Name = "btnorder";
            btnorder.Size = new Size(141, 29);
            btnorder.TabIndex = 11;
            btnorder.Text = "Order";
            btnorder.UseVisualStyleBackColor = false;
            btnorder.Click += btnOrder_Click;
            // 
            // cmbJugType
            // 
            cmbJugType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbJugType.FormattingEnabled = true;
            cmbJugType.Location = new Point(321, 432);
            cmbJugType.Name = "cmbJugType";
            cmbJugType.Size = new Size(180, 28);
            cmbJugType.TabIndex = 12;
            cmbJugType.SelectedIndexChanged += cmbJugType_SelectedIndexChanged_1;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.BackColor = Color.LightSkyBlue;
            lblQuantity.Font = new Font("Microsoft Tai Le", 10.8F);
            lblQuantity.ForeColor = Color.MidnightBlue;
            lblQuantity.Location = new Point(533, 409);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(78, 23);
            lblQuantity.TabIndex = 13;
            lblQuantity.Text = "Quantity";
            lblQuantity.Click += label3_Click_1;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(533, 432);
            numQuantity.Margin = new Padding(3, 4, 3, 4);
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(151, 27);
            numQuantity.TabIndex = 14;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // cmbBarangay
            // 
            cmbBarangay.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBarangay.FormattingEnabled = true;
            cmbBarangay.Location = new Point(322, 360);
            cmbBarangay.Margin = new Padding(3, 4, 3, 4);
            cmbBarangay.Name = "cmbBarangay";
            cmbBarangay.Size = new Size(362, 28);
            cmbBarangay.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.LightSkyBlue;
            label3.Font = new Font("Microsoft New Tai Lue", 10.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(306, 223);
            label3.Name = "label3";
            label3.Size = new Size(398, 24);
            label3.TabIndex = 16;
            label3.Text = "Keep the gallons flowing, and the bayad coming!";
            // 
            // form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._6af8a2c9_bda3_400a_9a2d_83c82351fcaa;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(982, 749);
            Controls.Add(label3);
            Controls.Add(cmbBarangay);
            Controls.Add(numQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(cmbJugType);
            Controls.Add(btnorder);
            Controls.Add(lblJugType);
            Controls.Add(lblAddress);
            Controls.Add(lblName);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(picaqua);
            ForeColor = SystemColors.ControlLightLight;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "form1";
            Text = "AquaTrack";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picaqua).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picaqua;
        private TextBox txtName;
        private ImageList imageList1;
        private Label label1;
        private Label label2;
        private Label lblName;
        private Label lblAddress;
        private Label lblJugType;
        private Button btnorder;
        private ColorDialog colorDialog1;
        private ComboBox cmbJugType;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private ComboBox cmbBarangay;
        private Label label3;
    }
}
