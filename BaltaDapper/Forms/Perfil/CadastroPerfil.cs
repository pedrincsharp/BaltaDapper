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

namespace BaltaDapper.Forms.Perfil
{
    public partial class CadastroPerfil : Form
    {
        public CadastroPerfil()
        {
            InitializeComponent();
        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            try
            {
                var profile = new Profile();
                profile.Name = txtName.Text;
                profile.Slug = txtSlug.Text;

                var repo = new Repository<Profile>();
                repo.Insert(profile);

                Interaction.MsgBox("Perfil cadastrado com sucesso!", MsgBoxStyle.Information, "Sucesso");
            }
            catch (Exception ex)
            {
                Interaction.MsgBox("Ocorreu um erro ao cadastrar o perfil: " + ex.Message, MsgBoxStyle.Critical, "Erro");
            }
        }
    }
}
