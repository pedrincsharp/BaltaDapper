using BaltaDapper.Models;
using BaltaDapper.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BaltaDapper.Forms.Usuario
{
    public partial class VinculoUsuarioPerfil : Form
    {
        private BindingList<UserProfile> userProfiles = new BindingList<UserProfile>();

        public VinculoUsuarioPerfil()
        {
            InitializeComponent();
            this.Load += VinculoUsuarioPerfil_Load;
        }

        private void VinculoUsuarioPerfil_Load(object sender, EventArgs e)
        {
            LimparDataBindings();
            ConfigurarGrid();
            CarregarComboBoxes();
        }

        private void LimparDataBindings()
        {
            // Limpa qualquer databinding automático
            cboUsers.DataBindings.Clear();
            cboProfile.DataBindings.Clear();
            grdUserProfile.DataBindings.Clear();
        }

        private void ConfigurarGrid()
        {
            // Configurações da grid
            grdUserProfile.AutoGenerateColumns = true;
            grdUserProfile.AllowUserToAddRows = false;
            grdUserProfile.AllowUserToDeleteRows = false;
            grdUserProfile.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdUserProfile.MultiSelect = false;
            grdUserProfile.ReadOnly = true;

            // Define a fonte de dados inicial
            grdUserProfile.DataSource = userProfiles;

            // Tratamento de erro
            grdUserProfile.DataError += grdUserProfile_DataError;
        }

        private void CarregarComboBoxes()
        {
            try
            {
                var users = new Repository<User>().Get();
                var profiles = new Repository<Profile>().Get();

                cboUsers.DataSource = users;
                cboUsers.DisplayMember = "Name";
                cboUsers.ValueMember = "Id";
                cboUsers.SelectedIndex = -1;

                cboProfile.DataSource = profiles;
                cboProfile.DisplayMember = "Name";
                cboProfile.ValueMember = "Id";
                cboProfile.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboUsers.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um usuário", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboProfile.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um perfil", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user = (User)cboUsers.SelectedItem;
            Profile profile = (Profile)cboProfile.SelectedItem;

            if (user == null || profile == null)
                return;

            // Verifica se já existe o vínculo
            bool jaExiste = userProfiles.Any(up =>
                up.UserId == user.Id && up.ProfileId == profile.Id);

            if (jaExiste)
            {
                MessageBox.Show("Este vínculo já existe!", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Adiciona o novo vínculo
            userProfiles.Add(new UserProfile
            {
                NameProfile = profile.Name,
                NameUser = user.Name,
                ProfileId = profile.Id,
                UserId = user.Id
            });

            // Atualiza a grid (BindingList atualiza automaticamente)
            grdUserProfile.Refresh();

            // Limpa a seleção dos combos
            cboProfile.SelectedIndex = -1;
            cboUsers.SelectedIndex = -1;
        }

        private void grdUserProfile_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Suprime erros de databinding
            e.ThrowException = false;
            e.Cancel = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var repo = new Repository<UserProfile>();
            repo.InsertMany(userProfiles);
            MessageBox.Show("Vínculos salvos com sucesso!", "Sucesso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}