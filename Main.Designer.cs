namespace PracticeSatellite_working_title_
{
    partial class Main
    {

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            button1 = new Button();
            splitContainer1 = new SplitContainer();
            ControlsButton = new Button();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            labelCurrentX = new Label();
            labelCurrentY = new Label();
            labelCurrentZ = new Label();
            labelSavedX = new Label();
            labelSavedY = new Label();
            labelSavedZ = new Label();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            SetPosButton = new Button();
            LoadPosButton = new Button();
            SavePosButton = new Button();
            GodModeButton = new Button();
            label1 = new Label();
            BoostFillButton = new Button();
            checkBoxFreezeBoost = new CheckBox();
            textBoxBoostValue = new TextBox();
            WispLockButton = new Button();
            comboBoxWisp = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(25, 25);
            button1.Name = "button1";
            button1.Size = new Size(89, 79);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.BackColor = Color.FromArgb(64, 64, 64);
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.FromArgb(37, 43, 58);
            splitContainer1.Panel1.Controls.Add(ControlsButton);
            splitContainer1.Panel1.Controls.Add(label7);
            splitContainer1.Panel1.Controls.Add(label6);
            splitContainer1.Panel1.Controls.Add(label5);
            splitContainer1.Panel1.Controls.Add(label4);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(labelCurrentX);
            splitContainer1.Panel1.Controls.Add(labelCurrentY);
            splitContainer1.Panel1.Controls.Add(labelCurrentZ);
            splitContainer1.Panel1.Controls.Add(labelSavedX);
            splitContainer1.Panel1.Controls.Add(labelSavedY);
            splitContainer1.Panel1.Controls.Add(labelSavedZ);
            splitContainer1.Panel1.Controls.Add(textBox3);
            splitContainer1.Panel1.Controls.Add(textBox2);
            splitContainer1.Panel1.Controls.Add(textBox1);
            splitContainer1.Panel1.Controls.Add(SetPosButton);
            splitContainer1.Panel1.Controls.Add(LoadPosButton);
            splitContainer1.Panel1.Controls.Add(SavePosButton);
            splitContainer1.Panel1.Controls.Add(button1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = Color.FromArgb(37, 43, 58);
            splitContainer1.Panel2.Controls.Add(GodModeButton);
            splitContainer1.Panel2.Controls.Add(label1);
            splitContainer1.Panel2.Controls.Add(BoostFillButton);
            splitContainer1.Panel2.Controls.Add(checkBoxFreezeBoost);
            splitContainer1.Panel2.Controls.Add(textBoxBoostValue);
            splitContainer1.Panel2.Controls.Add(WispLockButton);
            splitContainer1.Panel2.Controls.Add(comboBoxWisp);
            splitContainer1.Panel2.ForeColor = SystemColors.ActiveCaption;
            splitContainer1.Size = new Size(850, 450);
            splitContainer1.SplitterDistance = 703;
            splitContainer1.TabIndex = 1;
            // 
            // ControlsButton
            // 
            ControlsButton.Location = new Point(597, 412);
            ControlsButton.Name = "ControlsButton";
            ControlsButton.Size = new Size(93, 26);
            ControlsButton.TabIndex = 18;
            ControlsButton.Text = "Controls";
            ControlsButton.UseVisualStyleBackColor = true;
            ControlsButton.Click += ControlsButton_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ActiveCaption;
            label7.Location = new Point(489, 283);
            label7.Name = "label7";
            label7.Size = new Size(32, 30);
            label7.TabIndex = 17;
            label7.Text = "Y:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaption;
            label6.Location = new Point(489, 313);
            label6.Name = "label6";
            label6.Size = new Size(32, 30);
            label6.TabIndex = 16;
            label6.Text = "Z:";
            label6.Click += label6_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ActiveCaption;
            label5.Location = new Point(489, 253);
            label5.Name = "label5";
            label5.Size = new Size(33, 30);
            label5.TabIndex = 9;
            label5.Text = "X:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ActiveCaption;
            label4.Location = new Point(241, 224);
            label4.Name = "label4";
            label4.Size = new Size(185, 30);
            label4.TabIndex = 15;
            label4.Text = "SAVED POSITION";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaption;
            label3.Location = new Point(16, 224);
            label3.Name = "label3";
            label3.Size = new Size(215, 30);
            label3.TabIndex = 9;
            label3.Text = "CURRENT POSITION";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaption;
            label2.Location = new Point(128, 46);
            label2.Name = "label2";
            label2.Size = new Size(94, 30);
            label2.TabIndex = 9;
            label2.Text = "ATTACH";
            // 
            // labelCurrentX
            // 
            labelCurrentX.AutoSize = true;
            labelCurrentX.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCurrentX.ForeColor = Color.White;
            labelCurrentX.Location = new Point(16, 257);
            labelCurrentX.Name = "labelCurrentX";
            labelCurrentX.Size = new Size(47, 30);
            labelCurrentX.TabIndex = 9;
            labelCurrentX.Text = "X: -";
            // 
            // labelCurrentY
            // 
            labelCurrentY.AutoSize = true;
            labelCurrentY.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCurrentY.ForeColor = Color.White;
            labelCurrentY.Location = new Point(16, 287);
            labelCurrentY.Name = "labelCurrentY";
            labelCurrentY.Size = new Size(46, 30);
            labelCurrentY.TabIndex = 10;
            labelCurrentY.Text = "Y: -";
            // 
            // labelCurrentZ
            // 
            labelCurrentZ.AutoSize = true;
            labelCurrentZ.Font = new Font("Arial Narrow", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCurrentZ.ForeColor = Color.White;
            labelCurrentZ.Location = new Point(17, 318);
            labelCurrentZ.Name = "labelCurrentZ";
            labelCurrentZ.Size = new Size(40, 25);
            labelCurrentZ.TabIndex = 11;
            labelCurrentZ.Text = "Z: -";
            // 
            // labelSavedX
            // 
            labelSavedX.AutoSize = true;
            labelSavedX.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSavedX.ForeColor = Color.White;
            labelSavedX.Location = new Point(241, 257);
            labelSavedX.Name = "labelSavedX";
            labelSavedX.Size = new Size(47, 30);
            labelSavedX.TabIndex = 12;
            labelSavedX.Text = "X: -";
            // 
            // labelSavedY
            // 
            labelSavedY.AutoSize = true;
            labelSavedY.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSavedY.ForeColor = Color.White;
            labelSavedY.Location = new Point(241, 289);
            labelSavedY.Name = "labelSavedY";
            labelSavedY.Size = new Size(46, 30);
            labelSavedY.TabIndex = 13;
            labelSavedY.Text = "Y: -";
            // 
            // labelSavedZ
            // 
            labelSavedZ.AutoSize = true;
            labelSavedZ.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelSavedZ.ForeColor = Color.White;
            labelSavedZ.Location = new Point(242, 318);
            labelSavedZ.Name = "labelSavedZ";
            labelSavedZ.Size = new Size(46, 30);
            labelSavedZ.TabIndex = 14;
            labelSavedZ.Text = "Z: -";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(529, 318);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(126, 23);
            textBox3.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(529, 289);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(126, 23);
            textBox2.TabIndex = 5;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(529, 260);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(126, 23);
            textBox1.TabIndex = 4;
            // 
            // SetPosButton
            // 
            SetPosButton.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SetPosButton.Location = new Point(466, 140);
            SetPosButton.Name = "SetPosButton";
            SetPosButton.Size = new Size(189, 72);
            SetPosButton.TabIndex = 3;
            SetPosButton.Text = "Set Position";
            SetPosButton.UseVisualStyleBackColor = true;
            SetPosButton.Click += button8_Click;
            // 
            // LoadPosButton
            // 
            LoadPosButton.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LoadPosButton.Location = new Point(241, 140);
            LoadPosButton.Name = "LoadPosButton";
            LoadPosButton.Size = new Size(206, 72);
            LoadPosButton.TabIndex = 2;
            LoadPosButton.Text = "Load Position";
            LoadPosButton.UseVisualStyleBackColor = true;
            LoadPosButton.Click += button7_Click;
            // 
            // SavePosButton
            // 
            SavePosButton.BackColor = Color.Transparent;
            SavePosButton.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SavePosButton.Location = new Point(25, 140);
            SavePosButton.Name = "SavePosButton";
            SavePosButton.Size = new Size(196, 72);
            SavePosButton.TabIndex = 1;
            SavePosButton.Text = "Save Position";
            SavePosButton.UseVisualStyleBackColor = false;
            SavePosButton.Click += button6_Click;
            // 
            // GodModeButton
            // 
            GodModeButton.Image = (Image)resources.GetObject("GodModeButton.Image");
            GodModeButton.Location = new Point(30, 342);
            GodModeButton.Name = "GodModeButton";
            GodModeButton.Size = new Size(91, 81);
            GodModeButton.TabIndex = 2;
            GodModeButton.UseVisualStyleBackColor = true;
            GodModeButton.Click += button4_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaption;
            label1.Location = new Point(28, 25);
            label1.Name = "label1";
            label1.Size = new Size(91, 30);
            label1.TabIndex = 7;
            label1.Text = "CHEATS";
            // 
            // BoostFillButton
            // 
            BoostFillButton.ForeColor = Color.Transparent;
            BoostFillButton.Image = (Image)resources.GetObject("BoostFillButton.Image");
            BoostFillButton.Location = new Point(21, 79);
            BoostFillButton.Name = "BoostFillButton";
            BoostFillButton.Size = new Size(74, 72);
            BoostFillButton.TabIndex = 0;
            BoostFillButton.UseVisualStyleBackColor = true;
            BoostFillButton.Click += button2_Click;
            // 
            // checkBoxFreezeBoost
            // 
            checkBoxFreezeBoost.AutoSize = true;
            checkBoxFreezeBoost.ForeColor = SystemColors.ControlLightLight;
            checkBoxFreezeBoost.Location = new Point(19, 157);
            checkBoxFreezeBoost.Name = "checkBoxFreezeBoost";
            checkBoxFreezeBoost.Size = new Size(106, 19);
            checkBoxFreezeBoost.TabIndex = 4;
            checkBoxFreezeBoost.Text = "No Boost Drain";
            checkBoxFreezeBoost.UseVisualStyleBackColor = true;
            checkBoxFreezeBoost.CheckedChanged += checkBoxFreezeBoost_CheckedChanged;
            // 
            // textBoxBoostValue
            // 
            textBoxBoostValue.Location = new Point(101, 128);
            textBoxBoostValue.Name = "textBoxBoostValue";
            textBoxBoostValue.Size = new Size(24, 23);
            textBoxBoostValue.TabIndex = 5;
            textBoxBoostValue.Text = "100";
            textBoxBoostValue.KeyDown += textBoxBoostValue_KeyDown;
            textBoxBoostValue.Leave += textBoxBoostValue_Leave;
            // 
            // WispLockButton
            // 
            WispLockButton.Image = (Image)resources.GetObject("WispLockButton.Image");
            WispLockButton.Location = new Point(30, 202);
            WispLockButton.Name = "WispLockButton";
            WispLockButton.Size = new Size(91, 81);
            WispLockButton.TabIndex = 1;
            WispLockButton.UseVisualStyleBackColor = true;
            WispLockButton.Click += button3_Click;
            // 
            // comboBoxWisp
            // 
            comboBoxWisp.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxWisp.FormattingEnabled = true;
            comboBoxWisp.Items.AddRange(new object[] { "None", "Drill", "Laser", "Spike", "Rocket", "Frenzy", "Cube", "Hover", "Ghost" });
            comboBoxWisp.Location = new Point(27, 289);
            comboBoxWisp.Name = "comboBoxWisp";
            comboBoxWisp.Size = new Size(98, 23);
            comboBoxWisp.TabIndex = 8;
            comboBoxWisp.DropDown += comboBoxWisp_DropDown;
            comboBoxWisp.SelectedIndexChanged += comboBoxWisp_SelectedIndexChanged;
            comboBoxWisp.DropDownClosed += comboBoxWisp_DropDownClosed;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(850, 450);
            Controls.Add(splitContainer1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Main";
            Text = "Options Satellite";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private SplitContainer splitContainer1;
        private Button BoostFillButton;
        private Button WispLockButton;
        private Button GodModeButton;
        private Button SetPosButton;
        private Button LoadPosButton;
        private Button SavePosButton;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private CheckBox checkBoxFreezeBoost;
        private TextBox textBoxBoostValue;
        private Label label1;
        private ComboBox comboBoxWisp;
        private Label labelCurrentX;
        private Label labelCurrentY;
        private Label labelCurrentZ;
        private Label labelSavedX;
        private Label labelSavedY;
        private Label labelSavedZ;
        private Label label2;
        private Label label4;
        private Label label3;
        private Label label7;
        private Label label6;
        private Label label5;
        private Button ControlsButton;
    }
}