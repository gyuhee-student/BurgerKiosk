namespace BurgerKiosk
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblTitle = new Label();
            fontDialog1 = new FontDialog();
            btnOrder = new Button();
            btnReset = new Button();
            gboMenuSelection = new GroupBox();
            picChi = new PictureBox();
            picBul = new PictureBox();
            picHam = new PictureBox();
            rdoChi = new RadioButton();
            rdoBul = new RadioButton();
            rdoHam = new RadioButton();
            printDialog1 = new PrintDialog();
            gboAddOption = new GroupBox();
            chkSauce = new CheckBox();
            chkCheese = new CheckBox();
            chkCola = new CheckBox();
            chkPotato = new CheckBox();
            gboOrder = new GroupBox();
            lblPrice = new Label();
            lstOrder = new ListBox();
            gboMenuSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picChi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBul).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picHam).BeginInit();
            gboAddOption.SuspendLayout();
            gboOrder.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("한컴 울주 천전리 각석체", 22.125F, FontStyle.Bold, GraphicsUnit.Point, 129);
            lblTitle.ForeColor = Color.FromArgb(255, 128, 0);
            lblTitle.Location = new Point(49, 42);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(529, 67);
            lblTitle.TabIndex = 99;
            lblTitle.Text = "버거 주문 키오스크\r\n";
            lblTitle.Click += label1_Click;
            // 
            // btnOrder
            // 
            btnOrder.BackColor = Color.Green;
            btnOrder.Font = new Font("한컴 고딕", 16.1249981F, FontStyle.Regular, GraphicsUnit.Point, 129);
            btnOrder.ForeColor = Color.White;
            btnOrder.Location = new Point(960, 610);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(212, 84);
            btnOrder.TabIndex = 2;
            btnOrder.Text = "주문하기";
            btnOrder.UseVisualStyleBackColor = false;
            btnOrder.Click += btnOrder_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(192, 0, 0);
            btnReset.Font = new Font("한컴 고딕", 16.1249981F, FontStyle.Regular, GraphicsUnit.Point, 129);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(1195, 610);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(212, 84);
            btnReset.TabIndex = 3;
            btnReset.Text = "초기화";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // gboMenuSelection
            // 
            gboMenuSelection.Controls.Add(picChi);
            gboMenuSelection.Controls.Add(picBul);
            gboMenuSelection.Controls.Add(picHam);
            gboMenuSelection.Controls.Add(rdoChi);
            gboMenuSelection.Controls.Add(rdoBul);
            gboMenuSelection.Controls.Add(rdoHam);
            gboMenuSelection.Font = new Font("휴먼둥근헤드라인", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 129);
            gboMenuSelection.ForeColor = Color.Blue;
            gboMenuSelection.Location = new Point(49, 142);
            gboMenuSelection.Name = "gboMenuSelection";
            gboMenuSelection.Size = new Size(537, 579);
            gboMenuSelection.TabIndex = 0;
            gboMenuSelection.TabStop = false;
            gboMenuSelection.Text = "메뉴선택";
            gboMenuSelection.Enter += groupBox1_Enter;
            // 
            // picChi
            // 
            picChi.Image = (Image)resources.GetObject("picChi.Image");
            picChi.Location = new Point(318, 416);
            picChi.Name = "picChi";
            picChi.Size = new Size(200, 142);
            picChi.SizeMode = PictureBoxSizeMode.StretchImage;
            picChi.TabIndex = 9;
            picChi.TabStop = false;
            // 
            // picBul
            // 
            picBul.Image = (Image)resources.GetObject("picBul.Image");
            picBul.Location = new Point(318, 246);
            picBul.Name = "picBul";
            picBul.Size = new Size(200, 142);
            picBul.SizeMode = PictureBoxSizeMode.StretchImage;
            picBul.TabIndex = 8;
            picBul.TabStop = false;
            // 
            // picHam
            // 
            picHam.Image = (Image)resources.GetObject("picHam.Image");
            picHam.Location = new Point(319, 73);
            picHam.Name = "picHam";
            picHam.Size = new Size(200, 142);
            picHam.SizeMode = PictureBoxSizeMode.StretchImage;
            picHam.TabIndex = 7;
            picHam.TabStop = false;
            // 
            // rdoChi
            // 
            rdoChi.AutoSize = true;
            rdoChi.Font = new Font("휴먼엑스포", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 129);
            rdoChi.ForeColor = Color.Black;
            rdoChi.Location = new Point(0, 416);
            rdoChi.Name = "rdoChi";
            rdoChi.Size = new Size(197, 45);
            rdoChi.TabIndex = 2;
            rdoChi.TabStop = true;
            rdoChi.Text = "치킨버거";
            rdoChi.UseVisualStyleBackColor = true;
            rdoChi.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // rdoBul
            // 
            rdoBul.AutoSize = true;
            rdoBul.Font = new Font("휴먼엑스포", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 129);
            rdoBul.ForeColor = Color.Black;
            rdoBul.Location = new Point(8, 246);
            rdoBul.Name = "rdoBul";
            rdoBul.Size = new Size(234, 45);
            rdoBul.TabIndex = 1;
            rdoBul.TabStop = true;
            rdoBul.Text = "불고기버거";
            rdoBul.UseVisualStyleBackColor = true;
            rdoBul.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // rdoHam
            // 
            rdoHam.AutoSize = true;
            rdoHam.Font = new Font("휴먼엑스포", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 129);
            rdoHam.ForeColor = Color.Black;
            rdoHam.Location = new Point(8, 73);
            rdoHam.Name = "rdoHam";
            rdoHam.Size = new Size(160, 45);
            rdoHam.TabIndex = 0;
            rdoHam.TabStop = true;
            rdoHam.Text = "햄버거";
            rdoHam.UseVisualStyleBackColor = true;
            // 
            // printDialog1
            // 
            printDialog1.UseEXDialog = true;
            // 
            // gboAddOption
            // 
            gboAddOption.Controls.Add(chkSauce);
            gboAddOption.Controls.Add(chkCheese);
            gboAddOption.Controls.Add(chkCola);
            gboAddOption.Controls.Add(chkPotato);
            gboAddOption.Font = new Font("휴먼둥근헤드라인", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 129);
            gboAddOption.ForeColor = Color.Blue;
            gboAddOption.Location = new Point(613, 142);
            gboAddOption.Name = "gboAddOption";
            gboAddOption.Size = new Size(268, 579);
            gboAddOption.TabIndex = 1;
            gboAddOption.TabStop = false;
            gboAddOption.Text = "추가 옵션";
            // 
            // chkSauce
            // 
            chkSauce.AutoSize = true;
            chkSauce.Font = new Font("휴먼엑스포", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 129);
            chkSauce.ForeColor = Color.Black;
            chkSauce.Location = new Point(6, 451);
            chkSauce.Name = "chkSauce";
            chkSauce.Size = new Size(213, 45);
            chkSauce.TabIndex = 3;
            chkSauce.Text = "소스 추가";
            chkSauce.UseVisualStyleBackColor = true;
            // 
            // chkCheese
            // 
            chkCheese.AutoSize = true;
            chkCheese.Font = new Font("휴먼엑스포", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 129);
            chkCheese.ForeColor = Color.Black;
            chkCheese.Location = new Point(6, 328);
            chkCheese.Name = "chkCheese";
            chkCheese.Size = new Size(213, 45);
            chkCheese.TabIndex = 2;
            chkCheese.Text = "치즈 추가";
            chkCheese.UseVisualStyleBackColor = true;
            // 
            // chkCola
            // 
            chkCola.AutoSize = true;
            chkCola.Font = new Font("휴먼엑스포", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 129);
            chkCola.ForeColor = Color.Black;
            chkCola.Location = new Point(6, 198);
            chkCola.Name = "chkCola";
            chkCola.Size = new Size(124, 45);
            chkCola.TabIndex = 1;
            chkCola.Text = "콜라";
            chkCola.UseVisualStyleBackColor = true;
            // 
            // chkPotato
            // 
            chkPotato.AutoSize = true;
            chkPotato.Font = new Font("휴먼엑스포", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 129);
            chkPotato.ForeColor = Color.Black;
            chkPotato.Location = new Point(6, 73);
            chkPotato.Name = "chkPotato";
            chkPotato.Size = new Size(198, 45);
            chkPotato.TabIndex = 0;
            chkPotato.Text = "감자튀김";
            chkPotato.UseVisualStyleBackColor = true;
            // 
            // gboOrder
            // 
            gboOrder.Controls.Add(lblPrice);
            gboOrder.Controls.Add(lstOrder);
            gboOrder.Font = new Font("휴먼둥근헤드라인", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 129);
            gboOrder.ForeColor = Color.Blue;
            gboOrder.Location = new Point(951, 142);
            gboOrder.Name = "gboOrder";
            gboOrder.Size = new Size(456, 461);
            gboOrder.TabIndex = 4;
            gboOrder.TabStop = false;
            gboOrder.Text = "주문 내역";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("휴먼엑스포", 16.125F, FontStyle.Regular, GraphicsUnit.Point, 129);
            lblPrice.ForeColor = Color.FromArgb(255, 128, 0);
            lblPrice.Location = new Point(45, 384);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(145, 48);
            lblPrice.TabIndex = 1;
            lblPrice.Text = "label1";
            lblPrice.Click += lbl_Click;
            // 
            // lstOrder
            // 
            lstOrder.AccessibleName = "st";
            lstOrder.Font = new Font("휴먼둥근헤드라인", 12F, FontStyle.Regular, GraphicsUnit.Point, 129);
            lstOrder.FormattingEnabled = true;
            lstOrder.Location = new Point(36, 73);
            lstOrder.Name = "lstOrder";
            lstOrder.Size = new Size(393, 242);
            lstOrder.TabIndex = 0;
            lstOrder.TabStop = false;
            lstOrder.SelectedIndexChanged += lboOrderList_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(14F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1455, 733);
            Controls.Add(gboOrder);
            Controls.Add(gboAddOption);
            Controls.Add(gboMenuSelection);
            Controls.Add(btnReset);
            Controls.Add(btnOrder);
            Controls.Add(lblTitle);
            Name = "Form1";
            Text = "Burger Kiosk v1.0";
            gboMenuSelection.ResumeLayout(false);
            gboMenuSelection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picChi).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBul).EndInit();
            ((System.ComponentModel.ISupportInitialize)picHam).EndInit();
            gboAddOption.ResumeLayout(false);
            gboAddOption.PerformLayout();
            gboOrder.ResumeLayout(false);
            gboOrder.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private FontDialog fontDialog1;
        private Button btnOrder;
        private Button btnReset;
        private GroupBox gboMenuSelection;
        private RadioButton rdoBul;
        private RadioButton rdoHam;
        private RadioButton rdoChi;
        private PrintDialog printDialog1;
        private PictureBox picHam;
        private PictureBox picChi;
        private PictureBox picBul;
        private GroupBox gboAddOption;
        private CheckBox chkSauce;
        private CheckBox chkCheese;
        private CheckBox chkCola;
        private CheckBox chkPotato;
        private GroupBox gboOrder;
        private ListBox lstOrder;
        private Label lblPrice;
    }
}
