using SenacStore.Domain.Entities;
using SenacStore.Infrastructure.IoC;
using SenacStore.Infrastructure.Services;
using SenacStore.UI.Handlers;
using SenacStore.UI.InterfacesUI;
using SenacStore.UI.Navigation;
using SenacStore.UI.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SenacStore.UI
{
    public partial class frmMenu : Form, ICrudNavigator
    {
        private readonly Stack<UserControl> _historico = new Stack<UserControl>();
        private Usuario _usuario;
        public frmMenu()
        {
            InitializeComponent();
            guna2BorderlessForm1.ResizeForm = false;
        }

        public frmMenu(Usuario usuario)
        {
            InitializeComponent();
            _usuario = usuario ?? throw new ArgumentNullException(nameof(usuario));

            lblUsuario.Text = $"Bem-vindo(a), {_usuario.Nome}";
        }

        private async void frmMenu_Load(object? sender, EventArgs e)
        {
            await RefreshUsuarioAsync();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Abrir(new ucDashboard());
        }

        public void Abrir(UserControl controle)
        {
            panel.Controls.Clear();
            controle.Dock = DockStyle.Fill;
            panel.Controls.Add(controle);

            _historico.Push(controle);
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            Abrir(new ucCrudPadrao(
                new UsuarioHandler(this, IoC.UsuarioService(), IoC.TipoUsuarioService())));
        }

        private void btnProdutos_Click(object sender, EventArgs e)
        {
            Abrir(new ucCrudPadrao(
               new ProdutoHandler(this, IoC.ProdutoService(), IoC.CategoriaService())));
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            Abrir(new ucCrudPadrao(
            new CategoriaHandler(this, IoC.CategoriaService())));
        }

        private void btnTipoUsuario_Click(object sender, EventArgs e)
        {
            Abrir(new ucCrudPadrao(
           new TipoUsuarioHandler(this, IoC.TipoUsuarioService())));
        }

     

        private async Task RefreshUsuarioAsync()
        {
            if (_usuario == null) return;

            try
            {
                var u = await IoC.UsuarioService().ObterPorIdAsync(_usuario.Id) ?? _usuario;

                if (IsDisposed) return;

                _usuario = u;
                lblUsuario.Text = $"Bem-vindo(a), {_usuario.Nome}";
            }
            catch (ApiException)
            {
            }
        }

        public void Voltar()
        {
            if (_historico.Count <= 1) return;

            _historico.Pop(); // remove o controle atual

            var anterior = _historico.Peek(); // obtém o controle anterior sem removê-lo

            panel.Controls.Clear();
            anterior.Dock = DockStyle.Fill;
            panel.Controls.Add(anterior);

            if(anterior is IRefreshable refreshable)
            {
                AgendarRefresh(refreshable);
            }
        }

        private void AgendarRefresh(IRefreshable refreshable)
        {
            // implementar na próxima aula
        }

      
    }
}
