using BaltaDapper.Models;
using BaltaDapper.Repositories;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BaltaDapper.Forms.Usuario
{
    public partial class CadastroUsuario : Form
    {
        public CadastroUsuario()
        {
            InitializeComponent();
        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            try
            {
                User user = new User();
                user.Name = txtName.Text;
                user.Email = txtEmail.Text;
                user.PasswordHash = "HASH";
                user.Bio = txtBio.Text;
                user.Image = txtImage.Text;
                user.Slug = txtSlug.Text;

                var repo = new Repository<User>();
                repo.Insert(user);
                Interaction.MsgBox("Usuário cadastrado com sucesso!", MsgBoxStyle.Information, "Sucesso");
            }
            catch (Exception ex)
            {
                Interaction.MsgBox("Houve uma falha ao cadastrar o usuário", MsgBoxStyle.Critical, "Falha");
            }
        }
    }
}
