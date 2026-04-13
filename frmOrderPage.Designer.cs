namespace PizzaDesktopApp
{
    partial class frmOrderPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOrderPage));
            this.lblTitle = new System.Windows.Forms.Label();
            this.SizeGroup = new System.Windows.Forms.GroupBox();
            this.rbLarge = new System.Windows.Forms.RadioButton();
            this.rbMid = new System.Windows.Forms.RadioButton();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.OrderSummry = new System.Windows.Forms.GroupBox();
            this.tbWhereToEat = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tbCrustType = new System.Windows.Forms.TextBox();
            this.tbToppings = new System.Windows.Forms.RichTextBox();
            this.tbSize = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbChees = new System.Windows.Forms.CheckBox();
            this.gbToppings = new System.Windows.Forms.GroupBox();
            this.cbTomatoes = new System.Windows.Forms.CheckBox();
            this.cbGpepar = new System.Windows.Forms.CheckBox();
            this.cbOlives = new System.Windows.Forms.CheckBox();
            this.cbMash = new System.Windows.Forms.CheckBox();
            this.cbOnion = new System.Windows.Forms.CheckBox();
            this.gbCrusty = new System.Windows.Forms.GroupBox();
            this.rdThinkCrust = new System.Windows.Forms.RadioButton();
            this.rdThinCrust = new System.Windows.Forms.RadioButton();
            this.gbEat = new System.Windows.Forms.GroupBox();
            this.rbTakeOut = new System.Windows.Forms.RadioButton();
            this.rbEatIn = new System.Windows.Forms.RadioButton();
            this.lblPrice = new System.Windows.Forms.Label();
            this.btnOrder = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.SizeGroup.SuspendLayout();
            this.OrderSummry.SuspendLayout();
            this.gbToppings.SuspendLayout();
            this.gbCrusty.SuspendLayout();
            this.gbEat.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Olive;
            this.lblTitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTitle.Font = new System.Drawing.Font("Brush Script MT", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(219, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(392, 75);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Make your Pizza";
            // 
            // SizeGroup
            // 
            this.SizeGroup.BackColor = System.Drawing.Color.Olive;
            this.SizeGroup.Controls.Add(this.rbLarge);
            this.SizeGroup.Controls.Add(this.rbMid);
            this.SizeGroup.Controls.Add(this.rbSmall);
            this.SizeGroup.Location = new System.Drawing.Point(137, 111);
            this.SizeGroup.Name = "SizeGroup";
            this.SizeGroup.Size = new System.Drawing.Size(121, 121);
            this.SizeGroup.TabIndex = 1;
            this.SizeGroup.TabStop = false;
            this.SizeGroup.Text = "Size";
            // 
            // rbLarge
            // 
            this.rbLarge.AutoSize = true;
            this.rbLarge.Location = new System.Drawing.Point(28, 78);
            this.rbLarge.Name = "rbLarge";
            this.rbLarge.Size = new System.Drawing.Size(63, 20);
            this.rbLarge.TabIndex = 4;
            this.rbLarge.TabStop = true;
            this.rbLarge.Tag = "40";
            this.rbLarge.Text = "Large";
            this.rbLarge.UseVisualStyleBackColor = true;
            this.rbLarge.CheckedChanged += new System.EventHandler(this.rbLarge_CheckedChanged);
            // 
            // rbMid
            // 
            this.rbMid.AutoSize = true;
            this.rbMid.Location = new System.Drawing.Point(29, 52);
            this.rbMid.Name = "rbMid";
            this.rbMid.Size = new System.Drawing.Size(71, 20);
            this.rbMid.TabIndex = 3;
            this.rbMid.TabStop = true;
            this.rbMid.Tag = "30";
            this.rbMid.Text = "Miduim";
            this.rbMid.UseVisualStyleBackColor = true;
            this.rbMid.CheckedChanged += new System.EventHandler(this.rbMid_CheckedChanged);
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.Location = new System.Drawing.Point(29, 26);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(62, 20);
            this.rbSmall.TabIndex = 2;
            this.rbSmall.TabStop = true;
            this.rbSmall.Tag = "20";
            this.rbSmall.Text = "Small";
            this.rbSmall.UseVisualStyleBackColor = true;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.rbSmall_CheckedChanged);
            // 
            // OrderSummry
            // 
            this.OrderSummry.BackColor = System.Drawing.Color.Gray;
            this.OrderSummry.Controls.Add(this.tbWhereToEat);
            this.OrderSummry.Controls.Add(this.label5);
            this.OrderSummry.Controls.Add(this.tbCrustType);
            this.OrderSummry.Controls.Add(this.tbToppings);
            this.OrderSummry.Controls.Add(this.tbSize);
            this.OrderSummry.Controls.Add(this.label4);
            this.OrderSummry.Controls.Add(this.label3);
            this.OrderSummry.Controls.Add(this.label2);
            this.OrderSummry.Controls.Add(this.label1);
            this.OrderSummry.Location = new System.Drawing.Point(669, 111);
            this.OrderSummry.Name = "OrderSummry";
            this.OrderSummry.Size = new System.Drawing.Size(250, 262);
            this.OrderSummry.TabIndex = 2;
            this.OrderSummry.TabStop = false;
            this.OrderSummry.Text = "Order Summry";
            // 
            // tbWhereToEat
            // 
            this.tbWhereToEat.Location = new System.Drawing.Point(134, 211);
            this.tbWhereToEat.Name = "tbWhereToEat";
            this.tbWhereToEat.Size = new System.Drawing.Size(104, 22);
            this.tbWhereToEat.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(23, 211);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "Where To Eat : ";
            // 
            // tbCrustType
            // 
            this.tbCrustType.Location = new System.Drawing.Point(117, 158);
            this.tbCrustType.Name = "tbCrustType";
            this.tbCrustType.Size = new System.Drawing.Size(121, 22);
            this.tbCrustType.TabIndex = 6;
            // 
            // tbToppings
            // 
            this.tbToppings.Location = new System.Drawing.Point(97, 64);
            this.tbToppings.Name = "tbToppings";
            this.tbToppings.Size = new System.Drawing.Size(141, 69);
            this.tbToppings.TabIndex = 5;
            this.tbToppings.Text = "";
            // 
            // tbSize
            // 
            this.tbSize.Location = new System.Drawing.Point(72, 28);
            this.tbSize.Name = "tbSize";
            this.tbSize.Size = new System.Drawing.Size(166, 22);
            this.tbSize.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(17, 211);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 16);
            this.label4.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(17, 69);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Toppings :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(17, 161);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = " Crust Type :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(17, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = " Size :";
            // 
            // cbChees
            // 
            this.cbChees.AutoSize = true;
            this.cbChees.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbChees.Location = new System.Drawing.Point(6, 39);
            this.cbChees.Name = "cbChees";
            this.cbChees.Size = new System.Drawing.Size(112, 20);
            this.cbChees.TabIndex = 3;
            this.cbChees.Tag = "5";
            this.cbChees.Text = "Extra Chees";
            this.cbChees.UseVisualStyleBackColor = true;
            this.cbChees.CheckedChanged += new System.EventHandler(this.cbChees_CheckedChanged);
            // 
            // gbToppings
            // 
            this.gbToppings.BackColor = System.Drawing.Color.Olive;
            this.gbToppings.Controls.Add(this.cbTomatoes);
            this.gbToppings.Controls.Add(this.cbGpepar);
            this.gbToppings.Controls.Add(this.cbOlives);
            this.gbToppings.Controls.Add(this.cbMash);
            this.gbToppings.Controls.Add(this.cbOnion);
            this.gbToppings.Controls.Add(this.cbChees);
            this.gbToppings.Location = new System.Drawing.Point(344, 111);
            this.gbToppings.Name = "gbToppings";
            this.gbToppings.Size = new System.Drawing.Size(266, 135);
            this.gbToppings.TabIndex = 4;
            this.gbToppings.TabStop = false;
            this.gbToppings.Text = "Toppings : ";
            // 
            // cbTomatoes
            // 
            this.cbTomatoes.AutoSize = true;
            this.cbTomatoes.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTomatoes.Location = new System.Drawing.Point(135, 65);
            this.cbTomatoes.Name = "cbTomatoes";
            this.cbTomatoes.Size = new System.Drawing.Size(99, 20);
            this.cbTomatoes.TabIndex = 8;
            this.cbTomatoes.Tag = "5";
            this.cbTomatoes.Text = "Tomatoes";
            this.cbTomatoes.UseVisualStyleBackColor = true;
            this.cbTomatoes.CheckedChanged += new System.EventHandler(this.cbTomatoes_CheckedChanged);
            // 
            // cbGpepar
            // 
            this.cbGpepar.AutoSize = true;
            this.cbGpepar.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbGpepar.Location = new System.Drawing.Point(135, 91);
            this.cbGpepar.Name = "cbGpepar";
            this.cbGpepar.Size = new System.Drawing.Size(117, 20);
            this.cbGpepar.TabIndex = 7;
            this.cbGpepar.Tag = "5";
            this.cbGpepar.Text = "Green Pepar";
            this.cbGpepar.UseVisualStyleBackColor = true;
            this.cbGpepar.CheckedChanged += new System.EventHandler(this.cbGpepar_CheckedChanged);
            // 
            // cbOlives
            // 
            this.cbOlives.AutoSize = true;
            this.cbOlives.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOlives.Location = new System.Drawing.Point(6, 91);
            this.cbOlives.Name = "cbOlives";
            this.cbOlives.Size = new System.Drawing.Size(73, 20);
            this.cbOlives.TabIndex = 6;
            this.cbOlives.Tag = "5";
            this.cbOlives.Text = "Olives";
            this.cbOlives.UseVisualStyleBackColor = true;
            this.cbOlives.CheckedChanged += new System.EventHandler(this.cbOlives_CheckedChanged);
            // 
            // cbMash
            // 
            this.cbMash.AutoSize = true;
            this.cbMash.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMash.Location = new System.Drawing.Point(6, 65);
            this.cbMash.Name = "cbMash";
            this.cbMash.Size = new System.Drawing.Size(109, 20);
            this.cbMash.TabIndex = 5;
            this.cbMash.Tag = "5";
            this.cbMash.Text = "Mashrooms";
            this.cbMash.UseVisualStyleBackColor = true;
            this.cbMash.CheckedChanged += new System.EventHandler(this.cbMash_CheckedChanged);
            // 
            // cbOnion
            // 
            this.cbOnion.AutoSize = true;
            this.cbOnion.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbOnion.Location = new System.Drawing.Point(135, 39);
            this.cbOnion.Name = "cbOnion";
            this.cbOnion.Size = new System.Drawing.Size(69, 20);
            this.cbOnion.TabIndex = 4;
            this.cbOnion.Tag = "5";
            this.cbOnion.Text = "Onion";
            this.cbOnion.UseVisualStyleBackColor = true;
            this.cbOnion.CheckedChanged += new System.EventHandler(this.cbOnion_CheckedChanged);
            // 
            // gbCrusty
            // 
            this.gbCrusty.BackColor = System.Drawing.Color.Olive;
            this.gbCrusty.Controls.Add(this.rdThinkCrust);
            this.gbCrusty.Controls.Add(this.rdThinCrust);
            this.gbCrusty.Location = new System.Drawing.Point(137, 282);
            this.gbCrusty.Name = "gbCrusty";
            this.gbCrusty.Size = new System.Drawing.Size(121, 96);
            this.gbCrusty.TabIndex = 5;
            this.gbCrusty.TabStop = false;
            this.gbCrusty.Text = "Crusty Type";
            this.gbCrusty.Enter += new System.EventHandler(this.gbCrusty_Enter);
            // 
            // rdThinkCrust
            // 
            this.rdThinkCrust.AutoSize = true;
            this.rdThinkCrust.Location = new System.Drawing.Point(13, 57);
            this.rdThinkCrust.Name = "rdThinkCrust";
            this.rdThinkCrust.Size = new System.Drawing.Size(94, 20);
            this.rdThinkCrust.TabIndex = 3;
            this.rdThinkCrust.TabStop = true;
            this.rdThinkCrust.Tag = "10";
            this.rdThinkCrust.Text = "Think Crust";
            this.rdThinkCrust.UseVisualStyleBackColor = true;
            this.rdThinkCrust.CheckedChanged += new System.EventHandler(this.rdThinkCrust_CheckedChanged);
            // 
            // rdThinCrust
            // 
            this.rdThinCrust.AutoSize = true;
            this.rdThinCrust.Location = new System.Drawing.Point(13, 31);
            this.rdThinCrust.Name = "rdThinCrust";
            this.rdThinCrust.Size = new System.Drawing.Size(87, 20);
            this.rdThinCrust.TabIndex = 2;
            this.rdThinCrust.TabStop = true;
            this.rdThinCrust.Tag = "0";
            this.rdThinCrust.Text = "Thin Crust";
            this.rdThinCrust.UseVisualStyleBackColor = true;
            this.rdThinCrust.CheckedChanged += new System.EventHandler(this.rdThinCrust_CheckedChanged);
            // 
            // gbEat
            // 
            this.gbEat.BackColor = System.Drawing.Color.Olive;
            this.gbEat.Controls.Add(this.rbTakeOut);
            this.gbEat.Controls.Add(this.rbEatIn);
            this.gbEat.Location = new System.Drawing.Point(401, 282);
            this.gbEat.Name = "gbEat";
            this.gbEat.Size = new System.Drawing.Size(121, 96);
            this.gbEat.TabIndex = 6;
            this.gbEat.TabStop = false;
            this.gbEat.Text = "Where To Eat ";
            // 
            // rbTakeOut
            // 
            this.rbTakeOut.AutoSize = true;
            this.rbTakeOut.Location = new System.Drawing.Point(13, 57);
            this.rbTakeOut.Name = "rbTakeOut";
            this.rbTakeOut.Size = new System.Drawing.Size(83, 20);
            this.rbTakeOut.TabIndex = 3;
            this.rbTakeOut.TabStop = true;
            this.rbTakeOut.Text = "Take Out";
            this.rbTakeOut.UseVisualStyleBackColor = true;
            this.rbTakeOut.CheckedChanged += new System.EventHandler(this.rbTakeOut_CheckedChanged);
            // 
            // rbEatIn
            // 
            this.rbEatIn.AutoSize = true;
            this.rbEatIn.Location = new System.Drawing.Point(13, 31);
            this.rbEatIn.Name = "rbEatIn";
            this.rbEatIn.Size = new System.Drawing.Size(61, 20);
            this.rbEatIn.TabIndex = 2;
            this.rbEatIn.TabStop = true;
            this.rbEatIn.Text = "Eat In";
            this.rbEatIn.UseVisualStyleBackColor = true;
            this.rbEatIn.CheckedChanged += new System.EventHandler(this.rbEatIn_CheckedChanged);
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.BackColor = System.Drawing.Color.Olive;
            this.lblPrice.Font = new System.Drawing.Font("Snap ITC", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.Location = new System.Drawing.Point(761, 417);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(67, 61);
            this.lblPrice.TabIndex = 7;
            this.lblPrice.Text = "0";
            // 
            // btnOrder
            // 
            this.btnOrder.BackColor = System.Drawing.Color.Gray;
            this.btnOrder.Font = new System.Drawing.Font("Monotype Corsiva", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrder.Location = new System.Drawing.Point(299, 430);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(96, 34);
            this.btnOrder.TabIndex = 8;
            this.btnOrder.Text = "Order*";
            this.btnOrder.UseVisualStyleBackColor = false;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Gray;
            this.btnReset.Font = new System.Drawing.Font("Monotype Corsiva", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(466, 430);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(96, 34);
            this.btnReset.TabIndex = 9;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // frmOrderPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(960, 494);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnOrder);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.gbEat);
            this.Controls.Add(this.gbCrusty);
            this.Controls.Add(this.gbToppings);
            this.Controls.Add(this.OrderSummry);
            this.Controls.Add(this.SizeGroup);
            this.Controls.Add(this.lblTitle);
            this.Name = "frmOrderPage";
            this.Text = "frmOrderPage";
            this.SizeGroup.ResumeLayout(false);
            this.SizeGroup.PerformLayout();
            this.OrderSummry.ResumeLayout(false);
            this.OrderSummry.PerformLayout();
            this.gbToppings.ResumeLayout(false);
            this.gbToppings.PerformLayout();
            this.gbCrusty.ResumeLayout(false);
            this.gbCrusty.PerformLayout();
            this.gbEat.ResumeLayout(false);
            this.gbEat.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox SizeGroup;
        private System.Windows.Forms.RadioButton rbLarge;
        private System.Windows.Forms.RadioButton rbMid;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.GroupBox OrderSummry;
        private System.Windows.Forms.TextBox tbSize;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox cbChees;
        private System.Windows.Forms.RichTextBox tbToppings;
        private System.Windows.Forms.GroupBox gbToppings;
        private System.Windows.Forms.CheckBox cbMash;
        private System.Windows.Forms.CheckBox cbOnion;
        private System.Windows.Forms.CheckBox cbTomatoes;
        private System.Windows.Forms.CheckBox cbGpepar;
        private System.Windows.Forms.CheckBox cbOlives;
        private System.Windows.Forms.GroupBox gbCrusty;
        private System.Windows.Forms.RadioButton rdThinkCrust;
        private System.Windows.Forms.RadioButton rdThinCrust;
        private System.Windows.Forms.TextBox tbCrustType;
        private System.Windows.Forms.GroupBox gbEat;
        private System.Windows.Forms.RadioButton rbTakeOut;
        private System.Windows.Forms.RadioButton rbEatIn;
        private System.Windows.Forms.TextBox tbWhereToEat;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Button btnReset;
    }
}