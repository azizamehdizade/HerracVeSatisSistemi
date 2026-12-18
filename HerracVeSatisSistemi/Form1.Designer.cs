namespace HerracVeSatisSistemi
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            btnExit = new Button();
            btnNavSales = new Button();
            btnNavAuction = new Button();
            btnNavProducts = new Button();
            lblLogo = new Label();
            pnlHeader = new Panel();
            lblTimerDisplay = new Label();
            lblTitle = new Label();
            pnlContent = new Panel();
            dataGridView1 = new DataGridView();
            colAuctionID = new DataGridViewTextBoxColumn();
            colProduct = new DataGridViewTextBoxColumn();
            colBidder = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlFormBox = new Panel();
            btnClear = new Button();
            btnEndAuction = new Button();
            btnStartAuction = new Button();
            btnAddBid = new Button();
            txtNewBidAmount = new TextBox();
            lblNewBid = new Label();
            txtCurrentBid = new TextBox();
            lblCurrentBid = new Label();
            txtStartPrice = new TextBox();
            lblStartPrice = new Label();
            txtBidderName = new TextBox();
            lblBidder = new Label();
            cmbProducts = new ComboBox();
            lblProduct = new Label();
            txtAuctionCode = new TextBox();
            lblAuctionCode = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            errorProvider1 = new ErrorProvider(components);
            toolTip1 = new ToolTip(components);
            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnlFormBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(240, 244, 248);
            pnlSidebar.Controls.Add(btnExit);
            pnlSidebar.Controls.Add(btnNavSales);
            pnlSidebar.Controls.Add(btnNavAuction);
            pnlSidebar.Controls.Add(btnNavProducts);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(240, 880);
            pnlSidebar.TabIndex = 0;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnExit.BackColor = Color.FromArgb(239, 68, 68);
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(15, 788);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(210, 45);
            btnExit.TabIndex = 4;
            btnExit.Text = "🚪 Çıxış";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnNavSales
            // 
            btnNavSales.BackColor = Color.White;
            btnNavSales.Cursor = Cursors.Hand;
            btnNavSales.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnNavSales.FlatStyle = FlatStyle.Flat;
            btnNavSales.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            btnNavSales.ForeColor = Color.FromArgb(51, 65, 85);
            btnNavSales.Location = new Point(15, 196);
            btnNavSales.Name = "btnNavSales";
            btnNavSales.Size = new Size(210, 45);
            btnNavSales.TabIndex = 3;
            btnNavSales.Text = "📊 Satış Hesabatı";
            btnNavSales.UseVisualStyleBackColor = false;
            btnNavSales.Click += btnNavSales_Click;
            // 
            // btnNavAuction
            // 
            btnNavAuction.BackColor = Color.FromArgb(0, 120, 215);
            btnNavAuction.Cursor = Cursors.Hand;
            btnNavAuction.FlatAppearance.BorderSize = 0;
            btnNavAuction.FlatStyle = FlatStyle.Flat;
            btnNavAuction.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Pixel);
            btnNavAuction.ForeColor = Color.White;
            btnNavAuction.Location = new Point(15, 80);
            btnNavAuction.Name = "btnNavAuction";
            btnNavAuction.Size = new Size(210, 45);
            btnNavAuction.TabIndex = 1;
            btnNavAuction.Text = "⏱ Canlı Hərrac";
            btnNavAuction.UseVisualStyleBackColor = false;
            // 
            // btnNavProducts
            // 
            btnNavProducts.BackColor = Color.White;
            btnNavProducts.Cursor = Cursors.Hand;
            btnNavProducts.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnNavProducts.FlatStyle = FlatStyle.Flat;
            btnNavProducts.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            btnNavProducts.ForeColor = Color.FromArgb(51, 65, 85);
            btnNavProducts.Location = new Point(15, 138);
            btnNavProducts.Name = "btnNavProducts";
            btnNavProducts.Size = new Size(210, 45);
            btnNavProducts.TabIndex = 2;
            btnNavProducts.Text = "📦 Məhsul Kataloqu";
            btnNavProducts.UseVisualStyleBackColor = false;
            btnNavProducts.Click += btnNavProducts_Click;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Pixel);
            lblLogo.ForeColor = Color.FromArgb(0, 120, 215);
            lblLogo.Location = new Point(15, 20);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(215, 40);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "⚡ SMART HƏRRAC";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblTimerDisplay);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(240, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1251, 65);
            pnlHeader.TabIndex = 1;
            // 
            // lblTimerDisplay
            // 
            lblTimerDisplay.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTimerDisplay.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Pixel);
            lblTimerDisplay.ForeColor = Color.FromArgb(220, 38, 38);
            lblTimerDisplay.Location = new Point(961, 15);
            lblTimerDisplay.Name = "lblTimerDisplay";
            lblTimerDisplay.Size = new Size(265, 35);
            lblTimerDisplay.TabIndex = 1;
            lblTimerDisplay.Text = "⏱ Qalan Vaxt: 01:00";
            lblTimerDisplay.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 25F, FontStyle.Bold, GraphicsUnit.Pixel);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(25, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(620, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Hərrac Əməliyyatları və Canlı Satış Sistemi";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(248, 250, 252);
            pnlContent.Controls.Add(dataGridView1);
            pnlContent.Controls.Add(pnlFormBox);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(240, 65);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1251, 815);
            pnlContent.TabIndex = 2;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 40;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colAuctionID, colProduct, colBidder, colPrice, colStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(224, 242, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(380, 20);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 30;
            dataGridView1.RowTemplate.Height = 32;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(851, 775);
            dataGridView1.TabIndex = 1;
            // 
            // colAuctionID
            // 
            colAuctionID.HeaderText = "Hərrac Kodu";
            colAuctionID.MinimumWidth = 10;
            colAuctionID.Name = "colAuctionID";
            colAuctionID.ReadOnly = true;
            // 
            // colProduct
            // 
            colProduct.HeaderText = "Məhsul Adı";
            colProduct.MinimumWidth = 10;
            colProduct.Name = "colProduct";
            colProduct.ReadOnly = true;
            // 
            // colBidder
            // 
            colBidder.HeaderText = "İştirakçı";
            colBidder.MinimumWidth = 10;
            colBidder.Name = "colBidder";
            colBidder.ReadOnly = true;
            // 
            // colPrice
            // 
            colPrice.HeaderText = "Təklif Qiyməti";
            colPrice.MinimumWidth = 10;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 10;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // pnlFormBox
            // 
            pnlFormBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlFormBox.BackColor = Color.White;
            pnlFormBox.Controls.Add(btnClear);
            pnlFormBox.Controls.Add(btnEndAuction);
            pnlFormBox.Controls.Add(btnStartAuction);
            pnlFormBox.Controls.Add(btnAddBid);
            pnlFormBox.Controls.Add(txtNewBidAmount);
            pnlFormBox.Controls.Add(lblNewBid);
            pnlFormBox.Controls.Add(txtCurrentBid);
            pnlFormBox.Controls.Add(lblCurrentBid);
            pnlFormBox.Controls.Add(txtStartPrice);
            pnlFormBox.Controls.Add(lblStartPrice);
            pnlFormBox.Controls.Add(txtBidderName);
            pnlFormBox.Controls.Add(lblBidder);
            pnlFormBox.Controls.Add(cmbProducts);
            pnlFormBox.Controls.Add(lblProduct);
            pnlFormBox.Controls.Add(txtAuctionCode);
            pnlFormBox.Controls.Add(lblAuctionCode);
            pnlFormBox.Location = new Point(20, 20);
            pnlFormBox.Name = "pnlFormBox";
            pnlFormBox.Size = new Size(340, 775);
            pnlFormBox.TabIndex = 0;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(100, 116, 139);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(173, 482);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(145, 42);
            btnClear.TabIndex = 15;
            btnClear.Text = "🔄 TƏMİZLƏ";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnEndAuction
            // 
            btnEndAuction.BackColor = Color.FromArgb(239, 68, 68);
            btnEndAuction.Cursor = Cursors.Hand;
            btnEndAuction.FlatAppearance.BorderSize = 0;
            btnEndAuction.FlatStyle = FlatStyle.Flat;
            btnEndAuction.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            btnEndAuction.ForeColor = Color.White;
            btnEndAuction.Location = new Point(18, 482);
            btnEndAuction.Name = "btnEndAuction";
            btnEndAuction.Size = new Size(145, 42);
            btnEndAuction.TabIndex = 14;
            btnEndAuction.Text = "⏹ YEKUNLAŞDIR";
            btnEndAuction.UseVisualStyleBackColor = false;
            btnEndAuction.Click += btnEndAuction_Click;
            // 
            // btnStartAuction
            // 
            btnStartAuction.BackColor = Color.FromArgb(0, 120, 215);
            btnStartAuction.Cursor = Cursors.Hand;
            btnStartAuction.FlatAppearance.BorderSize = 0;
            btnStartAuction.FlatStyle = FlatStyle.Flat;
            btnStartAuction.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            btnStartAuction.ForeColor = Color.White;
            btnStartAuction.Location = new Point(18, 425);
            btnStartAuction.Name = "btnStartAuction";
            btnStartAuction.Size = new Size(145, 42);
            btnStartAuction.TabIndex = 13;
            btnStartAuction.Text = "▶ BAŞLAT";
            btnStartAuction.UseVisualStyleBackColor = false;
            btnStartAuction.Click += btnStartAuction_Click;
            // 
            // btnAddBid
            // 
            btnAddBid.BackColor = Color.FromArgb(16, 185, 129);
            btnAddBid.Cursor = Cursors.Hand;
            btnAddBid.FlatAppearance.BorderSize = 0;
            btnAddBid.FlatStyle = FlatStyle.Flat;
            btnAddBid.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
            btnAddBid.ForeColor = Color.White;
            btnAddBid.Location = new Point(177, 425);
            btnAddBid.Name = "btnAddBid";
            btnAddBid.Size = new Size(145, 42);
            btnAddBid.TabIndex = 12;
            btnAddBid.Text = "➕ TƏKLİF VER";
            btnAddBid.UseVisualStyleBackColor = false;
            btnAddBid.Click += btnAddBid_Click;
            // 
            // txtNewBidAmount
            // 
            txtNewBidAmount.BackColor = Color.FromArgb(241, 245, 249);
            txtNewBidAmount.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtNewBidAmount.Location = new Point(18, 360);
            txtNewBidAmount.Name = "txtNewBidAmount";
            txtNewBidAmount.Size = new Size(304, 26);
            txtNewBidAmount.TabIndex = 11;
            // 
            // lblNewBid
            // 
            lblNewBid.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Pixel);
            lblNewBid.ForeColor = Color.FromArgb(71, 85, 105);
            lblNewBid.Location = new Point(18, 338);
            lblNewBid.Name = "lblNewBid";
            lblNewBid.Size = new Size(300, 20);
            lblNewBid.TabIndex = 10;
            lblNewBid.Text = "YENİ TƏKLİF MƏBLƏĞİ";
            // 
            // txtCurrentBid
            // 
            txtCurrentBid.BackColor = Color.FromArgb(241, 245, 249);
            txtCurrentBid.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            txtCurrentBid.Location = new Point(18, 296);
            txtCurrentBid.Name = "txtCurrentBid";
            txtCurrentBid.ReadOnly = true;
            txtCurrentBid.Size = new Size(304, 26);
            txtCurrentBid.TabIndex = 9;
            // 
            // lblCurrentBid
            // 
            lblCurrentBid.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Pixel);
            lblCurrentBid.ForeColor = Color.FromArgb(71, 85, 105);
            lblCurrentBid.Location = new Point(18, 274);
            lblCurrentBid.Name = "lblCurrentBid";
            lblCurrentBid.Size = new Size(300, 20);
            lblCurrentBid.TabIndex = 8;
            lblCurrentBid.Text = "HAZIRKI ƏN YÜKSƏK TƏKLİF";
            // 
            // txtStartPrice
            // 
            txtStartPrice.BackColor = Color.FromArgb(241, 245, 249);
            txtStartPrice.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtStartPrice.Location = new Point(18, 232);
            txtStartPrice.Name = "txtStartPrice";
            txtStartPrice.ReadOnly = true;
            txtStartPrice.Size = new Size(304, 26);
            txtStartPrice.TabIndex = 7;
            // 
            // lblStartPrice
            // 
            lblStartPrice.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Pixel);
            lblStartPrice.ForeColor = Color.FromArgb(71, 85, 105);
            lblStartPrice.Location = new Point(18, 210);
            lblStartPrice.Name = "lblStartPrice";
            lblStartPrice.Size = new Size(300, 20);
            lblStartPrice.TabIndex = 6;
            lblStartPrice.Text = "BAŞLANĞIC QİYMƏTİ";
            // 
            // txtBidderName
            // 
            txtBidderName.BackColor = Color.FromArgb(241, 245, 249);
            txtBidderName.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtBidderName.Location = new Point(18, 168);
            txtBidderName.Name = "txtBidderName";
            txtBidderName.Size = new Size(304, 26);
            txtBidderName.TabIndex = 5;
            // 
            // lblBidder
            // 
            lblBidder.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Pixel);
            lblBidder.ForeColor = Color.FromArgb(71, 85, 105);
            lblBidder.Location = new Point(18, 146);
            lblBidder.Name = "lblBidder";
            lblBidder.Size = new Size(300, 20);
            lblBidder.TabIndex = 4;
            lblBidder.Text = "İŞTİRAKÇI / ALICI KODU";
            // 
            // cmbProducts
            // 
            cmbProducts.BackColor = Color.FromArgb(241, 245, 249);
            cmbProducts.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducts.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
            cmbProducts.FormattingEnabled = true;
            cmbProducts.Items.AddRange(new object[] { "MHS-001 (iPhone 16 Pro Max 256GB)", "MHS-002 (BMW F30 M-Sport 2018)", "MHS-003 (MacBook Pro M3 Max)" });
            cmbProducts.Location = new Point(18, 104);
            cmbProducts.Name = "cmbProducts";
            cmbProducts.Size = new Size(304, 25);
            cmbProducts.TabIndex = 3;
            cmbProducts.SelectedIndexChanged += cmbProducts_SelectedIndexChanged;
            // 
            // lblProduct
            // 
            lblProduct.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Pixel);
            lblProduct.ForeColor = Color.FromArgb(71, 85, 105);
            lblProduct.Location = new Point(18, 82);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(300, 20);
            lblProduct.TabIndex = 2;
            lblProduct.Text = "MƏHSUL SEÇİMİ";
            // 
            // txtAuctionCode
            // 
            txtAuctionCode.BackColor = Color.FromArgb(241, 245, 249);
            txtAuctionCode.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtAuctionCode.Location = new Point(18, 40);
            txtAuctionCode.Name = "txtAuctionCode";
            txtAuctionCode.Size = new Size(304, 26);
            txtAuctionCode.TabIndex = 1;
            // 
            // lblAuctionCode
            // 
            lblAuctionCode.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Pixel);
            lblAuctionCode.ForeColor = Color.FromArgb(71, 85, 105);
            lblAuctionCode.Location = new Point(18, 18);
            lblAuctionCode.Name = "lblAuctionCode";
            lblAuctionCode.Size = new Size(300, 20);
            lblAuctionCode.TabIndex = 0;
            lblAuctionCode.Text = "HƏRRAC KODU";
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1491, 880);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1150, 680);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Smart Auction ERP v2.0";
            Load += Form1_Load;
            pnlSidebar.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnlFormBox.ResumeLayout(false);
            pnlFormBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnNavAuction;
        private System.Windows.Forms.Button btnNavProducts;
        private System.Windows.Forms.Button btnNavSales;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTimerDisplay;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlFormBox;
        private System.Windows.Forms.Label lblAuctionCode;
        private System.Windows.Forms.TextBox txtAuctionCode;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProducts;
        private System.Windows.Forms.Label lblBidder;
        private System.Windows.Forms.TextBox txtBidderName;
        private System.Windows.Forms.Label lblStartPrice;
        private System.Windows.Forms.TextBox txtStartPrice;
        private System.Windows.Forms.Label lblCurrentBid;
        private System.Windows.Forms.TextBox txtCurrentBid;
        private System.Windows.Forms.Label lblNewBid;
        private System.Windows.Forms.TextBox txtNewBidAmount;
        private System.Windows.Forms.Button btnAddBid;
        private System.Windows.Forms.Button btnStartAuction;
        private System.Windows.Forms.Button btnEndAuction;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAuctionID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBidder;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}