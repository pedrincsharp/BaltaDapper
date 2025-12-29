namespace BaltaDapper.Forms.Usuario
{
    partial class VinculoUsuarioPerfil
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
            components = new System.ComponentModel.Container();
            btnAdd = new Button();
            btnSave = new Button();
            cboUsers = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            cboProfile = new ComboBox();
            userProfileBindingSource = new BindingSource(components);
            grdUserProfile = new DataGridView();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            userIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            profileIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nameProfileDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nameUserDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)userProfileBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grdUserProfile).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 129);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Adicionar";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(479, 129);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 2;
            btnSave.Text = "Salvar";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // cboUsers
            // 
            cboUsers.FormattingEnabled = true;
            cboUsers.Location = new Point(12, 31);
            cboUsers.Name = "cboUsers";
            cboUsers.Size = new Size(542, 23);
            cboUsers.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 4;
            label1.Text = "Nome";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 69);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 6;
            label2.Text = "Perfil";
            // 
            // cboProfile
            // 
            cboProfile.FormattingEnabled = true;
            cboProfile.Location = new Point(12, 91);
            cboProfile.Name = "cboProfile";
            cboProfile.Size = new Size(542, 23);
            cboProfile.TabIndex = 5;
            // 
            // userProfileBindingSource
            // 
            userProfileBindingSource.DataSource = typeof(Models.UserProfile);
            // 
            // grdUserProfile
            // 
            grdUserProfile.AllowUserToAddRows = false;
            grdUserProfile.AllowUserToDeleteRows = false;
            grdUserProfile.AutoGenerateColumns = false;
            grdUserProfile.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdUserProfile.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, userIdDataGridViewTextBoxColumn, profileIdDataGridViewTextBoxColumn, nameProfileDataGridViewTextBoxColumn, nameUserDataGridViewTextBoxColumn });
            grdUserProfile.DataSource = userProfileBindingSource;
            grdUserProfile.Location = new Point(12, 158);
            grdUserProfile.Name = "grdUserProfile";
            grdUserProfile.ReadOnly = true;
            grdUserProfile.Size = new Size(542, 248);
            grdUserProfile.TabIndex = 7;
            grdUserProfile.DataError += grdUserProfile_DataError;
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn.HeaderText = "Id";
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            idDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // userIdDataGridViewTextBoxColumn
            // 
            userIdDataGridViewTextBoxColumn.DataPropertyName = "UserId";
            userIdDataGridViewTextBoxColumn.HeaderText = "UserId";
            userIdDataGridViewTextBoxColumn.Name = "userIdDataGridViewTextBoxColumn";
            userIdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // profileIdDataGridViewTextBoxColumn
            // 
            profileIdDataGridViewTextBoxColumn.DataPropertyName = "ProfileId";
            profileIdDataGridViewTextBoxColumn.HeaderText = "ProfileId";
            profileIdDataGridViewTextBoxColumn.Name = "profileIdDataGridViewTextBoxColumn";
            profileIdDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nameProfileDataGridViewTextBoxColumn
            // 
            nameProfileDataGridViewTextBoxColumn.DataPropertyName = "NameProfile";
            nameProfileDataGridViewTextBoxColumn.HeaderText = "NameProfile";
            nameProfileDataGridViewTextBoxColumn.Name = "nameProfileDataGridViewTextBoxColumn";
            nameProfileDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // nameUserDataGridViewTextBoxColumn
            // 
            nameUserDataGridViewTextBoxColumn.DataPropertyName = "NameUser";
            nameUserDataGridViewTextBoxColumn.HeaderText = "NameUser";
            nameUserDataGridViewTextBoxColumn.Name = "nameUserDataGridViewTextBoxColumn";
            nameUserDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // VinculoUsuarioPerfil
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(571, 418);
            Controls.Add(grdUserProfile);
            Controls.Add(label2);
            Controls.Add(cboProfile);
            Controls.Add(label1);
            Controls.Add(cboUsers);
            Controls.Add(btnSave);
            Controls.Add(btnAdd);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "VinculoUsuarioPerfil";
            Text = "Vincular Usuário x Perfil";
            Load += VinculoUsuarioPerfil_Load;
            ((System.ComponentModel.ISupportInitialize)userProfileBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)grdUserProfile).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnAdd;
        private Button btnSave;
        private ComboBox cboUsers;
        private Label label1;
        private Label label2;
        private ComboBox cboProfile;
        private BindingSource userProfileBindingSource;
        private DataGridView grdUserProfile;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn userIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn profileIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameProfileDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nameUserDataGridViewTextBoxColumn;
    }
}