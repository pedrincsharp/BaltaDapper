using BaltaDapper.Forms.Perfil;
using BaltaDapper.Forms.Usuario;

namespace BaltaDapper
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void cadastroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new CadastroUsuario().ShowDialog();
        }

        private void cadastroToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new CadastroPerfil().ShowDialog();
        }

        private void vínculoUsuárioXPerfilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new VinculoUsuarioPerfil().ShowDialog();
        }
    }
}
