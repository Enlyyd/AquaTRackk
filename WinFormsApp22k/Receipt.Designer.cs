namespace WinFormsApp22k
{
    partial class Receipt
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnClose = new Button();
            lblQuantity = new Label();
            lblReceiptTitle = new Label();
            lblJugType = new Label();
            lblAddress = new Label();
            lblCustomer = new Label();
            label1 = new Label();
            picaqua = new PictureBox();
            lblDistance = new Label();
            lblJugPrice = new Label();
            lblShippingFee = new Label();
            lblSubtotal = new Label();
            lblTotal = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)picaqua).BeginInit();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Navy;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(371, 569);
            btnClose.Margin = new Padding(3, 4, 3, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(298, 31);
            btnClose.TabIndex = 32;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnCancel_Click;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.BackColor = Color.WhiteSmoke;
            lblQuantity.Font = new Font("Microsoft Tai Le", 10.8F);
            lblQuantity.ForeColor = Color.MidnightBlue;
            lblQuantity.Location = new Point(298, 338);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(82, 23);
            lblQuantity.TabIndex = 30;
            lblQuantity.Text = "Quantity:";
            // 
            // lblReceiptTitle
            // 
            lblReceiptTitle.AutoSize = true;
            lblReceiptTitle.BackColor = Color.WhiteSmoke;
            lblReceiptTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReceiptTitle.ForeColor = Color.MidnightBlue;
            lblReceiptTitle.Location = new Point(449, 196);
            lblReceiptTitle.Name = "lblReceiptTitle";
            lblReceiptTitle.Size = new Size(145, 25);
            lblReceiptTitle.TabIndex = 29;
            lblReceiptTitle.Text = "Order Receipt";
            lblReceiptTitle.Click += lblReceiptTitle_Click;
            // 
            // lblJugType
            // 
            lblJugType.AutoSize = true;
            lblJugType.BackColor = Color.WhiteSmoke;
            lblJugType.Font = new Font("Microsoft Tai Le", 10.8F);
            lblJugType.ForeColor = Color.MidnightBlue;
            lblJugType.Location = new Point(299, 315);
            lblJugType.Name = "lblJugType";
            lblJugType.Size = new Size(84, 23);
            lblJugType.TabIndex = 28;
            lblJugType.Text = "Jug Type:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.BackColor = Color.WhiteSmoke;
            lblAddress.Font = new Font("Microsoft Tai Le", 10.8F);
            lblAddress.ForeColor = Color.MidnightBlue;
            lblAddress.Location = new Point(299, 261);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(79, 23);
            lblAddress.TabIndex = 27;
            lblAddress.Text = "Address:";
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.BackColor = Color.WhiteSmoke;
            lblCustomer.Font = new Font("Microsoft Tai Le", 10.8F, FontStyle.Underline, GraphicsUnit.Point, 0);
            lblCustomer.ForeColor = Color.MidnightBlue;
            lblCustomer.Location = new Point(299, 235);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(143, 23);
            lblCustomer.TabIndex = 26;
            lblCustomer.Text = "Customer Name:";
            lblCustomer.Click += lblCustomer_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.WhiteSmoke;
            label1.Font = new Font("Bahnschrift", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(423, 155);
            label1.Name = "label1";
            label1.Size = new Size(205, 41);
            label1.TabIndex = 25;
            label1.Text = "AQUATRACK";
            // 
            // picaqua
            // 
            picaqua.BackColor = Color.WhiteSmoke;
            picaqua.Location = new Point(241, 127);
            picaqua.Name = "picaqua";
            picaqua.Size = new Size(551, 493);
            picaqua.TabIndex = 24;
            picaqua.TabStop = false;
            picaqua.Click += picaqua_Click;
            // 
            // lblDistance
            // 
            lblDistance.AutoSize = true;
            lblDistance.BackColor = Color.WhiteSmoke;
            lblDistance.Font = new Font("Microsoft Tai Le", 10.8F);
            lblDistance.ForeColor = Color.MidnightBlue;
            lblDistance.Location = new Point(299, 288);
            lblDistance.Name = "lblDistance";
            lblDistance.Size = new Size(81, 23);
            lblDistance.TabIndex = 34;
            lblDistance.Text = "Distance:";
            // 
            // lblJugPrice
            // 
            lblJugPrice.AutoSize = true;
            lblJugPrice.BackColor = Color.WhiteSmoke;
            lblJugPrice.Font = new Font("Microsoft Tai Le", 10.8F);
            lblJugPrice.ForeColor = Color.MidnightBlue;
            lblJugPrice.Location = new Point(299, 384);
            lblJugPrice.Name = "lblJugPrice";
            lblJugPrice.Size = new Size(83, 23);
            lblJugPrice.TabIndex = 35;
            lblJugPrice.Text = "Jug Price:";
            // 
            // lblShippingFee
            // 
            lblShippingFee.AutoSize = true;
            lblShippingFee.BackColor = Color.WhiteSmoke;
            lblShippingFee.Font = new Font("Microsoft Tai Le", 10.8F);
            lblShippingFee.ForeColor = Color.MidnightBlue;
            lblShippingFee.Location = new Point(299, 434);
            lblShippingFee.Name = "lblShippingFee";
            lblShippingFee.Size = new Size(109, 23);
            lblShippingFee.TabIndex = 36;
            lblShippingFee.Text = "Delivery Fee:";
            lblShippingFee.Click += lblShippingFee_Click;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.BackColor = Color.WhiteSmoke;
            lblSubtotal.Font = new Font("Microsoft Tai Le", 10.8F);
            lblSubtotal.ForeColor = Color.MidnightBlue;
            lblSubtotal.Location = new Point(299, 411);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(81, 23);
            lblSubtotal.TabIndex = 37;
            lblSubtotal.Text = "Subtotal:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.WhiteSmoke;
            lblTotal.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.MidnightBlue;
            lblTotal.Location = new Point(299, 477);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(148, 25);
            lblTotal.TabIndex = 38;
            lblTotal.Text = "Total Amount:";
            lblTotal.Click += lblTotal_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.WhiteSmoke;
            label2.Font = new Font("Bahnschrift SemiBold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(388, 502);
            label2.Name = "label2";
            label2.Size = new Size(266, 28);
            label2.TabIndex = 39;
            label2.Text = "Thank You For Ordering!!";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.WhiteSmoke;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(258, 210);
            label3.Name = "label3";
            label3.Size = new Size(516, 25);
            label3.TabIndex = 40;
            label3.Text = "- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - ";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.WhiteSmoke;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.MidnightBlue;
            label4.Location = new Point(258, 452);
            label4.Name = "label4";
            label4.Size = new Size(516, 25);
            label4.TabIndex = 41;
            label4.Text = "- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - ";
            // 
            // Receipt
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._6af8a2c9_bda3_400a_9a2d_83c82351fcaa;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(982, 749);
            Controls.Add(lblShippingFee);
            Controls.Add(label4);
            Controls.Add(lblReceiptTitle);
            Controls.Add(lblCustomer);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblTotal);
            Controls.Add(lblSubtotal);
            Controls.Add(lblJugPrice);
            Controls.Add(lblDistance);
            Controls.Add(btnClose);
            Controls.Add(lblQuantity);
            Controls.Add(lblJugType);
            Controls.Add(lblAddress);
            Controls.Add(label1);
            Controls.Add(picaqua);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Receipt";
            Text = "Receipt";
            ((System.ComponentModel.ISupportInitialize)picaqua).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClose;
        private Label lblQuantity;
        private Label lblReceiptTitle;
        private Label lblJugType;
        private Label lblAddress;
        private Label lblCustomer;
        private Label label1;
        private PictureBox picaqua;
        private Label lblDistance;
        private Label lblJugPrice;
        private Label lblShippingFee;
        private Label lblSubtotal;
        private Label lblTotal;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}