using ConfigEditor.Common;

namespace ConfigEditor
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            pnlCard = new System.Windows.Forms.Panel();
            lblUsername = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            lblPassword = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            btnSignIn = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            lblBrand = new System.Windows.Forms.Label();
            lblTagline = new System.Windows.Forms.Label();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = System.Drawing.Color.FromArgb(245, 247, 248);
            pnlCard.Controls.Add(lblUsername);
            pnlCard.Controls.Add(txtUsername);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(txtPassword);
            pnlCard.Controls.Add(btnSignIn);
            pnlCard.Controls.Add(btnCancel);
            pnlCard.Location = new System.Drawing.Point(40, 100);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new System.Drawing.Size(400, 260);
            pnlCard.TabIndex = 2;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblUsername.ForeColor = System.Drawing.Color.FromArgb(30, 40, 45);
            lblUsername.Location = new System.Drawing.Point(20, 24);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(64, 15);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new System.Drawing.Point(20, 48);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(360, 23);
            txtUsername.TabIndex = 0;
            txtUsername.Text = "Tracksure Admin";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblPassword.ForeColor = System.Drawing.Color.FromArgb(30, 40, 45);
            lblPassword.Location = new System.Drawing.Point(20, 90);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(59, 15);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new System.Drawing.Point(20, 114);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(360, 23);
            txtPassword.TabIndex = 1;
            txtPassword.Text = "Admin@123";
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnSignIn
            // 
            btnSignIn.BackColor = System.Drawing.Color.FromArgb(45, 74, 72);
            btnSignIn.FlatAppearance.BorderSize = 0;
            btnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSignIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            btnSignIn.ForeColor = System.Drawing.Color.White;
            btnSignIn.Location = new System.Drawing.Point(20, 170);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new System.Drawing.Size(220, 38);
            btnSignIn.TabIndex = 2;
            btnSignIn.Text = "Sign In";
            btnSignIn.UseVisualStyleBackColor = false;
            btnSignIn.Click += btnSignIn_Click;
            // 
            // btnCancel
            // 
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.Location = new System.Drawing.Point(260, 170);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(120, 38);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.BackColor = System.Drawing.Color.Transparent;
            lblBrand.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            lblBrand.ForeColor = System.Drawing.Color.White;
            lblBrand.Location = new System.Drawing.Point(40, 30);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new System.Drawing.Size(254, 32);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "🔒  Tracksure Admin";
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.BackColor = System.Drawing.Color.Transparent;
            lblTagline.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            lblTagline.ForeColor = System.Drawing.Color.FromArgb(220, 235, 240);
            lblTagline.Location = new System.Drawing.Point(45, 70);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new System.Drawing.Size(322, 17);
            lblTagline.TabIndex = 1;
            lblTagline.Text = "Sign in to configure hardware, products and cameras.";
            // 
            // LoginForm
            // 
            AcceptButton = btnSignIn;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(45, 74, 72);
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(480, 400);
            Controls.Add(lblBrand);
            Controls.Add(lblTagline);
            Controls.Add(pnlCard);
            Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Sign In — Tracksure Admin";
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Panel   pnlCard;
        private System.Windows.Forms.Label   lblBrand;
        private System.Windows.Forms.Label   lblTagline;
        private System.Windows.Forms.Label   lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label   lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button  btnSignIn;
        private System.Windows.Forms.Button  btnCancel;
    }
}
