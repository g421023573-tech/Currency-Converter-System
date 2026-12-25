namespace CurrencyConverter
{
    partial class FavoritesForm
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
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnUseFavorite = new System.Windows.Forms.Button();
            this.btnDeleteFavorite = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvFavorites
            // 
            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvFavorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFavorites.Location = new System.Drawing.Point(36, 103);
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.Size = new System.Drawing.Size(800, 400);
            this.dgvFavorites.TabIndex = 0;
            this.dgvFavorites.Visible = false;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Arial", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.lblTitle.Location = new System.Drawing.Point(140, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 60);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "العملات المفضلة";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnUseFavorite
            // 
            this.btnUseFavorite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(103)))));
            this.btnUseFavorite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUseFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUseFavorite.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUseFavorite.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnUseFavorite.Location = new System.Drawing.Point(480, 554);
            this.btnUseFavorite.Name = "btnUseFavorite";
            this.btnUseFavorite.Size = new System.Drawing.Size(180, 45);
            this.btnUseFavorite.TabIndex = 2;
            this.btnUseFavorite.Text = "استخدام زوج العملات";
            this.btnUseFavorite.UseVisualStyleBackColor = false;
            this.btnUseFavorite.Click += new System.EventHandler(this.btnUseFavorite_Click);
            // 
            // btnDeleteFavorite
            // 
            this.btnDeleteFavorite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnDeleteFavorite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteFavorite.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteFavorite.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnDeleteFavorite.Location = new System.Drawing.Point(250, 554);
            this.btnDeleteFavorite.Name = "btnDeleteFavorite";
            this.btnDeleteFavorite.Size = new System.Drawing.Size(180, 45);
            this.btnDeleteFavorite.TabIndex = 3;
            this.btnDeleteFavorite.Text = "حذف من المفضلة";
            this.btnDeleteFavorite.UseVisualStyleBackColor = false;
            this.btnDeleteFavorite.Click += new System.EventHandler(this.btnDeleteFavorite_Click);
            // 
            // FavoritesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(864, 611);
            this.Controls.Add(this.btnDeleteFavorite);
            this.Controls.Add(this.btnUseFavorite);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvFavorites);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FavoritesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "العملات المفضلة";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnUseFavorite;
        private System.Windows.Forms.Button btnDeleteFavorite;
    }
}