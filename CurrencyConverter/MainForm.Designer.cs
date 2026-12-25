namespace CurrencyConverter
{
    partial class MainForm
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnToggleSidebar = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnFavorites = new System.Windows.Forms.Button();
            this.btnconverter = new System.Windows.Forms.Button();
            this.btnRates = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.lblQuickInfo = new System.Windows.Forms.Label();
            this.pnlBaseCurrency = new System.Windows.Forms.Panel();
            this.lblBaseCurrencyValue = new System.Windows.Forms.Label();
            this.lblBaseCurrencyTitle = new System.Windows.Forms.Label();
            this.pnlLastUpdate = new System.Windows.Forms.Panel();
            this.lblLastUpdateDate = new System.Windows.Forms.Label();
            this.lblLastUpdateTitle = new System.Windows.Forms.Label();
            this.pnlCurrencies = new System.Windows.Forms.Panel();
            this.lblCurrenciesCount = new System.Windows.Forms.Label();
            this.lblCurrenciesTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlBaseCurrency.SuspendLayout();
            this.pnlLastUpdate.SuspendLayout();
            this.pnlCurrencies.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.pnlSidebar.Controls.Add(this.btnToggleSidebar);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnHistory);
            this.pnlSidebar.Controls.Add(this.btnFavorites);
            this.pnlSidebar.Controls.Add(this.btnconverter);
            this.pnlSidebar.Controls.Add(this.btnRates);
            this.pnlSidebar.Controls.Add(this.btnHome);
            this.pnlSidebar.Controls.Add(this.lblAppTitle);
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 650);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnToggleSidebar
            // 
            this.btnToggleSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.btnToggleSidebar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleSidebar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleSidebar.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToggleSidebar.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnToggleSidebar.Location = new System.Drawing.Point(10, 85);
            this.btnToggleSidebar.Name = "btnToggleSidebar";
            this.btnToggleSidebar.Size = new System.Drawing.Size(45, 40);
            this.btnToggleSidebar.TabIndex = 6;
            this.btnToggleSidebar.Text = "☰";
            this.btnToggleSidebar.UseVisualStyleBackColor = false;
            this.btnToggleSidebar.Click += new System.EventHandler(this.btnToggleSidebar_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Maroon;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnLogout.Location = new System.Drawing.Point(11, 565);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 45);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "تسجيل الخروج";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHistory.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnHistory.Location = new System.Drawing.Point(10, 360);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(200, 45);
            this.btnHistory.TabIndex = 4;
            this.btnHistory.Text = "التحليل التاريخي";
            this.btnHistory.UseVisualStyleBackColor = true;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnFavorites
            // 
            this.btnFavorites.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFavorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorites.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFavorites.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnFavorites.Location = new System.Drawing.Point(10, 305);
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Size = new System.Drawing.Size(200, 45);
            this.btnFavorites.TabIndex = 1;
            this.btnFavorites.Text = "العملات المفضلة";
            this.btnFavorites.UseVisualStyleBackColor = true;
            this.btnFavorites.Click += new System.EventHandler(this.btnFavorites_Click);
            // 
            // btnconverter
            // 
            this.btnconverter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnconverter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnconverter.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnconverter.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnconverter.Location = new System.Drawing.Point(10, 250);
            this.btnconverter.Name = "btnconverter";
            this.btnconverter.Size = new System.Drawing.Size(200, 45);
            this.btnconverter.TabIndex = 3;
            this.btnconverter.Text = "تحويل العملات";
            this.btnconverter.UseVisualStyleBackColor = true;
            this.btnconverter.Click += new System.EventHandler(this.btnconverter_Click);
            // 
            // btnRates
            // 
            this.btnRates.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRates.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRates.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnRates.Location = new System.Drawing.Point(10, 195);
            this.btnRates.Name = "btnRates";
            this.btnRates.Size = new System.Drawing.Size(200, 45);
            this.btnRates.TabIndex = 2;
            this.btnRates.Text = "اسعار العملات";
            this.btnRates.UseVisualStyleBackColor = true;
            this.btnRates.Click += new System.EventHandler(this.btnRates_Click);
            // 
            // btnHome
            // 
            this.btnHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnHome.Location = new System.Drawing.Point(10, 140);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(200, 45);
            this.btnHome.TabIndex = 1;
            this.btnHome.Text = "الرىيسية";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAppTitle.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppTitle.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblAppTitle.Location = new System.Drawing.Point(10, 25);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(200, 55);
            this.lblAppTitle.TabIndex = 1;
            this.lblAppTitle.Text = "محول العملات";
            this.lblAppTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            this.pnlContent.Controls.Add(this.lblQuickInfo);
            this.pnlContent.Controls.Add(this.pnlBaseCurrency);
            this.pnlContent.Controls.Add(this.pnlLastUpdate);
            this.pnlContent.Controls.Add(this.pnlCurrencies);
            this.pnlContent.Controls.Add(this.lblDescription);
            this.pnlContent.Controls.Add(this.lblWelcome);
            this.pnlContent.Location = new System.Drawing.Point(220, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(880, 650);
            this.pnlContent.TabIndex = 1;
            // 
            // lblQuickInfo
            // 
            this.lblQuickInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblQuickInfo.Font = new System.Drawing.Font("Arial", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuickInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblQuickInfo.Location = new System.Drawing.Point(65, 480);
            this.lblQuickInfo.Name = "lblQuickInfo";
            this.lblQuickInfo.Size = new System.Drawing.Size(750, 60);
            this.lblQuickInfo.TabIndex = 5;
            this.lblQuickInfo.Text = "ابدأ باستخدام القائمة الجانبية للوصول إلى خدمات التطبيق";
            this.lblQuickInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlBaseCurrency
            // 
            this.pnlBaseCurrency.BackColor = System.Drawing.Color.NavajoWhite;
            this.pnlBaseCurrency.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBaseCurrency.Controls.Add(this.lblBaseCurrencyValue);
            this.pnlBaseCurrency.Controls.Add(this.lblBaseCurrencyTitle);
            this.pnlBaseCurrency.Location = new System.Drawing.Point(600, 300);
            this.pnlBaseCurrency.Name = "pnlBaseCurrency";
            this.pnlBaseCurrency.Size = new System.Drawing.Size(220, 140);
            this.pnlBaseCurrency.TabIndex = 4;
            // 
            // lblBaseCurrencyValue
            // 
            this.lblBaseCurrencyValue.BackColor = System.Drawing.Color.Transparent;
            this.lblBaseCurrencyValue.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaseCurrencyValue.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblBaseCurrencyValue.Location = new System.Drawing.Point(10, 65);
            this.lblBaseCurrencyValue.Name = "lblBaseCurrencyValue";
            this.lblBaseCurrencyValue.Size = new System.Drawing.Size(200, 60);
            this.lblBaseCurrencyValue.TabIndex = 2;
            this.lblBaseCurrencyValue.Text = "USD";
            this.lblBaseCurrencyValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBaseCurrencyTitle
            // 
            this.lblBaseCurrencyTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBaseCurrencyTitle.Font = new System.Drawing.Font("Arial", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaseCurrencyTitle.ForeColor = System.Drawing.Color.Brown;
            this.lblBaseCurrencyTitle.Location = new System.Drawing.Point(10, 15);
            this.lblBaseCurrencyTitle.Name = "lblBaseCurrencyTitle";
            this.lblBaseCurrencyTitle.Size = new System.Drawing.Size(200, 40);
            this.lblBaseCurrencyTitle.TabIndex = 1;
            this.lblBaseCurrencyTitle.Text = "العملة الأساسية";
            this.lblBaseCurrencyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlLastUpdate
            // 
            this.pnlLastUpdate.BackColor = System.Drawing.Color.LightGreen;
            this.pnlLastUpdate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLastUpdate.Controls.Add(this.lblLastUpdateDate);
            this.pnlLastUpdate.Controls.Add(this.lblLastUpdateTitle);
            this.pnlLastUpdate.Location = new System.Drawing.Point(350, 300);
            this.pnlLastUpdate.Name = "pnlLastUpdate";
            this.pnlLastUpdate.Size = new System.Drawing.Size(220, 140);
            this.pnlLastUpdate.TabIndex = 3;
            // 
            // lblLastUpdateDate
            // 
            this.lblLastUpdateDate.BackColor = System.Drawing.Color.Transparent;
            this.lblLastUpdateDate.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastUpdateDate.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblLastUpdateDate.Location = new System.Drawing.Point(10, 65);
            this.lblLastUpdateDate.Name = "lblLastUpdateDate";
            this.lblLastUpdateDate.Size = new System.Drawing.Size(200, 60);
            this.lblLastUpdateDate.TabIndex = 2;
            this.lblLastUpdateDate.Text = "01-12-2026";
            this.lblLastUpdateDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLastUpdateTitle
            // 
            this.lblLastUpdateTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblLastUpdateTitle.Font = new System.Drawing.Font("Arial", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastUpdateTitle.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblLastUpdateTitle.Location = new System.Drawing.Point(10, 15);
            this.lblLastUpdateTitle.Name = "lblLastUpdateTitle";
            this.lblLastUpdateTitle.Size = new System.Drawing.Size(200, 40);
            this.lblLastUpdateTitle.TabIndex = 1;
            this.lblLastUpdateTitle.Text = "آخر تحديث للأسعار";
            this.lblLastUpdateTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLastUpdateTitle.Click += new System.EventHandler(this.label1_Click);
            // 
            // pnlCurrencies
            // 
            this.pnlCurrencies.BackColor = System.Drawing.Color.LightBlue;
            this.pnlCurrencies.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCurrencies.Controls.Add(this.lblCurrenciesCount);
            this.pnlCurrencies.Controls.Add(this.lblCurrenciesTitle);
            this.pnlCurrencies.Location = new System.Drawing.Point(100, 300);
            this.pnlCurrencies.Name = "pnlCurrencies";
            this.pnlCurrencies.Size = new System.Drawing.Size(220, 140);
            this.pnlCurrencies.TabIndex = 2;
            // 
            // lblCurrenciesCount
            // 
            this.lblCurrenciesCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrenciesCount.Font = new System.Drawing.Font("Arial", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrenciesCount.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblCurrenciesCount.Location = new System.Drawing.Point(10, 65);
            this.lblCurrenciesCount.Name = "lblCurrenciesCount";
            this.lblCurrenciesCount.Size = new System.Drawing.Size(200, 60);
            this.lblCurrenciesCount.TabIndex = 3;
            this.lblCurrenciesCount.Text = "11";
            this.lblCurrenciesCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCurrenciesTitle
            // 
            this.lblCurrenciesTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrenciesTitle.Font = new System.Drawing.Font("Arial", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrenciesTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblCurrenciesTitle.Location = new System.Drawing.Point(10, 15);
            this.lblCurrenciesTitle.Name = "lblCurrenciesTitle";
            this.lblCurrenciesTitle.Size = new System.Drawing.Size(200, 40);
            this.lblCurrenciesTitle.TabIndex = 0;
            this.lblCurrenciesTitle.Text = "العملات المتاحة";
            this.lblCurrenciesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDescription
            // 
            this.lblDescription.BackColor = System.Drawing.Color.Transparent;
            this.lblDescription.Font = new System.Drawing.Font("Arial", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.ForeColor = System.Drawing.Color.DarkGray;
            this.lblDescription.Location = new System.Drawing.Point(115, 180);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(650, 50);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "تطبيق يساعدك على معرفة اسعار العملات وتحويلها بسهولة";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWelcome
            // 
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblWelcome.Location = new System.Drawing.Point(140, 100);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(600, 70);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "مرحبا بك في محول العملات";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(1084, 611);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "محول العملات";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlBaseCurrency.ResumeLayout(false);
            this.pnlLastUpdate.ResumeLayout(false);
            this.pnlCurrencies.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnRates;
        private System.Windows.Forms.Button btnconverter;
        private System.Windows.Forms.Button btnFavorites;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlCurrencies;
        private System.Windows.Forms.Label lblCurrenciesTitle;
        private System.Windows.Forms.Label lblCurrenciesCount;
        private System.Windows.Forms.Panel pnlLastUpdate;
        private System.Windows.Forms.Label lblLastUpdateTitle;
        private System.Windows.Forms.Label lblLastUpdateDate;
        private System.Windows.Forms.Panel pnlBaseCurrency;
        private System.Windows.Forms.Label lblBaseCurrencyValue;
        private System.Windows.Forms.Label lblBaseCurrencyTitle;
        private System.Windows.Forms.Label lblQuickInfo;
        private System.Windows.Forms.Button btnToggleSidebar;
    }
}