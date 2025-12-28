namespace BaltaDapper.Forms.Usuario
{
    partial class CadastroUsuario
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
            txtName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtEmail = new TextBox();
            label3 = new Label();
            txtBio = new RichTextBox();
            label4 = new Label();
            txtImage = new TextBox();
            label5 = new Label();
            txtSlug = new TextBox();
            btnCadastro = new Button();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 29);
            txtName.Name = "txtName";
            txtName.Size = new Size(329, 23);
            txtName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 11);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 1;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 61);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 3;
            label2.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(12, 79);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(329, 23);
            txtEmail.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 120);
            label3.Name = "label3";
            label3.Size = new Size(24, 15);
            label3.TabIndex = 5;
            label3.Text = "Bio";
            // 
            // txtBio
            // 
            txtBio.Location = new Point(12, 138);
            txtBio.Name = "txtBio";
            txtBio.Size = new Size(329, 122);
            txtBio.TabIndex = 6;
            txtBio.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 273);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 8;
            label4.Text = "Imagem";
            // 
            // txtImage
            // 
            txtImage.Location = new Point(12, 291);
            txtImage.Name = "txtImage";
            txtImage.Size = new Size(329, 23);
            txtImage.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 329);
            label5.Name = "label5";
            label5.Size = new Size(30, 15);
            label5.TabIndex = 10;
            label5.Text = "Slug";
            // 
            // txtSlug
            // 
            txtSlug.Location = new Point(12, 347);
            txtSlug.Name = "txtSlug";
            txtSlug.Size = new Size(329, 23);
            txtSlug.TabIndex = 9;
            // 
            // btnCadastro
            // 
            btnCadastro.Location = new Point(226, 376);
            btnCadastro.Name = "btnCadastro";
            btnCadastro.Size = new Size(115, 34);
            btnCadastro.TabIndex = 11;
            btnCadastro.Text = "Cadastrar";
            btnCadastro.UseVisualStyleBackColor = true;
            btnCadastro.Click += btnCadastro_Click;
            // 
            // CadastroUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(356, 422);
            Controls.Add(btnCadastro);
            Controls.Add(label5);
            Controls.Add(txtSlug);
            Controls.Add(label4);
            Controls.Add(txtImage);
            Controls.Add(txtBio);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtEmail);
            Controls.Add(label1);
            Controls.Add(txtName);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CadastroUsuario";
            Text = "CadastroUsuario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private Label label1;
        private Label label2;
        private TextBox txtEmail;
        private Label label3;
        private RichTextBox txtBio;
        private Label label4;
        private TextBox txtImage;
        private Label label5;
        private TextBox txtSlug;
        private Button btnCadastro;
    }
}