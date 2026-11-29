using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace VendeAi;

public class MainForm : Form
{
    private readonly Color azul = Color.FromArgb(37, 74, 235);
    private readonly Color marinho = Color.FromArgb(15, 30, 60);
    private readonly Color fundo = Color.FromArgb(245, 247, 251);
    private readonly Color texto = Color.FromArgb(20, 30, 60);
    private Panel conteudo = null!;
    private Label tituloJanela = null!;
    private Image? logo;
    private Form? paginaAtual;
    private string? destinoAtual;
    private readonly System.Collections.Generic.Dictionary<string, IconButton> botoes = new();

    public MainForm(string nomeUsuario)
    {
        Text = "VendeAí | Produtos";
        Font = new Font("Segoe UI", 10);
        DoubleBuffered = true;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1180, 720);
        BackColor = fundo;
        MaximizedBounds = Screen.FromPoint(Cursor.Position).WorkingArea;
        WindowState = FormWindowState.Maximized;
        SuspendLayout();
        var area = new Panel { Dock = DockStyle.Fill, BackColor = fundo };
        Controls.Add(area);
        var menu = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = marinho };
        area.Controls.Add(menu);
        var caminhoLogo = Path.Combine(AppContext.BaseDirectory, "Assets", "logo-vendeai.png");
        if (File.Exists(caminhoLogo))
        {
            menu.Controls.Add(new PictureBox
            {
                Image = logo = new Bitmap(caminhoLogo), SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(20, 24), Size = new Size(190, 65), BackColor = marinho
            });
        }
        else
        {
            menu.Controls.Add(new Label
            {
                Text = "🛒 VendeAí", ForeColor = Color.White,
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                Location = new Point(22, 32), AutoSize = true
            });
        }
        menu.Controls.Add(new Label
        {
            Text = "Gestão de vendas", ForeColor = Color.FromArgb(160, 175, 200),
            Font = new Font("Segoe UI", 9), Location = new Point(34, 86), AutoSize = true
        });

        int menuY = 135;
        foreach (var item in new (IconChar Icone, string Nome)[]
        {
            (IconChar.House, "Painel"), (IconChar.Box, "Produtos"),
            (IconChar.Users, "Clientes"), (IconChar.ClipboardList, "Pedidos"),
            (IconChar.CartShopping, "Compras"), (IconChar.BoxesStacked, "Separação"),
            (IconChar.ShieldHalved, "Permissões")
        })
        {
            var destino = item.Nome;
            var botao = CriarBotaoMenu(menu, item.Icone, destino, menuY, destino == "Produtos");
            botoes[destino] = botao;
            botao.Click += (_, _) => Navegar(destino);
            menuY += 55;
        }
        var configuracoes = CriarBotaoMenu(menu, IconChar.Gear, "Configurações", 0, false);
        configuracoes.Dock = DockStyle.Bottom;
        configuracoes.Height = 60;


        var principal = new Panel { Dock = DockStyle.Fill, BackColor = fundo };
        area.Controls.Add(principal);
        area.Controls.SetChildIndex(principal, 0);
        area.Controls.SetChildIndex(menu, 1);
        var topo = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White };
        var usuario = new Label { Text = nomeUsuario, ForeColor = texto,
            Font = new Font("Segoe UI", 9, FontStyle.Bold), Dock = DockStyle.Right,
            AutoSize = false, Width = 250, TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(0, 0, 35, 0) };
        topo.Controls.Add(usuario);
        conteudo = new Panel { Dock = DockStyle.Fill, BackColor = fundo };
        principal.Controls.Add(conteudo);
        principal.Controls.Add(topo);
        principal.Controls.SetChildIndex(conteudo, 0);
        principal.Controls.SetChildIndex(topo, 1);
        var barra = CriarBarraTitulo();
        Controls.Add(barra);
        Controls.SetChildIndex(area, 0);
        Controls.SetChildIndex(barra, 1);
        ResumeLayout(true);
        Load += (_, _) => Navegar("Produtos");
    }

    private void Navegar(string destino)
    {
        if (destinoAtual == destino)
        {
            if (paginaAtual is ManterProdutosForm produtos) produtos.VoltarParaListaPrincipal();
            return;
        }
        Form? nova = destino switch
        {
            "Produtos" => new ManterProdutosForm(true),
            "Clientes" => new ManterClientesForm(true),
            "Pedidos" => new ManterPedidosForm(true),
            "Compras" => new ManterComprasForm(true),
            _ => null
        };
        if (nova == null)
        {
            MessageBox.Show("Esta página ainda não foi implementada.", "VendeAí");
            return;
        }
        nova.TopLevel = false;
        nova.FormBorderStyle = FormBorderStyle.None;
        nova.Dock = DockStyle.Fill;
        conteudo.SuspendLayout();
        try
        {
            conteudo.Controls.Add(nova);
            nova.BringToFront();
            nova.Show();
            if (paginaAtual != null) { conteudo.Controls.Remove(paginaAtual); paginaAtual.Dispose(); }
            paginaAtual = nova;
            destinoAtual = destino;
            Text = tituloJanela.Text = "VendeAí | " + destino;
            foreach (var item in botoes)
            {
                bool ativo = item.Key == destino;
                item.Value.BackColor = ativo ? azul : marinho;
                item.Value.FlatAppearance.MouseOverBackColor = ativo ? azul : Color.FromArgb(25, 45, 82);
                foreach (Control c in item.Value.Controls)
                    if (c is Label l) l.Font = new Font("Segoe UI", 10, ativo ? FontStyle.Bold : FontStyle.Regular);
            }
        }
        finally { conteudo.ResumeLayout(true); }
    }

    protected override CreateParams CreateParams
    {
        get { var p = base.CreateParams; p.ExStyle |= 0x02000000; return p; }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) { logo?.Dispose(); logo = null; }
    }

    private IconButton CriarBotaoMenu(Panel menu, IconChar icone, string nome, int y, bool ativo)
    {
        var botao = new IconButton
        {
            Text = "", IconChar = IconChar.None, Location = new Point(15, y),
            Size = new Size(200, 45), BackColor = ativo ? azul : marinho,
            ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand, TabStop = true
        };
        {
            void ArredondarDestaque()
            {
                if (botao.Width <= 0 || botao.Height <= 0) return;
                ArredondarRegiao(botao, 8);
            }
            botao.SizeChanged += (_, _) => ArredondarDestaque();
            ArredondarDestaque();
        }
        botao.FlatAppearance.BorderSize = 0;
        botao.FlatAppearance.MouseOverBackColor = ativo ? azul : Color.FromArgb(25, 45, 82);
        var figura = new IconPictureBox
        {
            IconChar = icone, IconColor = Color.White, IconSize = 21,
            Location = new Point(17, 11), Size = new Size(24, 24),
            SizeMode = PictureBoxSizeMode.CenterImage, BackColor = Color.Transparent,
            Cursor = Cursors.Hand
        };
        var legenda = new Label
        {
            Text = nome, ForeColor = Color.White, BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 10, ativo ? FontStyle.Bold : FontStyle.Regular),
            Location = new Point(48, 0), Size = new Size(145, 45),
            TextAlign = ContentAlignment.MiddleLeft, Cursor = Cursors.Hand
        };
        figura.Click += (_, _) => botao.PerformClick();
        legenda.Click += (_, _) => botao.PerformClick();
        botao.Controls.Add(figura);
        botao.Controls.Add(legenda);
        menu.Controls.Add(botao);
        return botao;
    }

    private Panel CriarBarraTitulo()
    {
        var barra = new Panel { Dock = DockStyle.Top, Height = 25, BackColor = Color.FromArgb(34, 59, 96) };
        var icone = new IconPictureBox
        {
            IconChar = IconChar.CartShopping, IconColor = Color.White,
            IconSize = 17, Size = new Size(20, 20), Location = new Point(15, 4),
            BackColor = barra.BackColor
        };
        barra.Controls.Add(icone);
        tituloJanela = new Label
        {
            Text = "VendeAí | Produtos", ForeColor = Color.White,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Location = new Point(43, 5), AutoSize = true
        };
        barra.Controls.Add(tituloJanela);
        Button BotaoJanela(string textoBotao, string nome)
        {
            var botao = new Button
            {
                Name = nome, Text = textoBotao, Dock = DockStyle.Right, Width = 46,
                FlatStyle = FlatStyle.Flat, ForeColor = Color.White,
                BackColor = barra.BackColor, Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand, TabStop = false
            };
            botao.FlatAppearance.BorderSize = 0;
            botao.FlatAppearance.MouseOverBackColor = nome == "Fechar"
                ? Color.FromArgb(190, 40, 55) : Color.FromArgb(25, 45, 82);
            return botao;
        }
        var fechar = BotaoJanela("✕", "Fechar");
        var maximizar = BotaoJanela("□", "Maximizar");
        var minimizar = BotaoJanela("─", "Minimizar");
        fechar.Click += (_, _) => Close();
        minimizar.Click += (_, _) => WindowState = FormWindowState.Minimized;
        maximizar.Click += (_, _) => AlternarMaximizacao();
        SizeChanged += (_, _) => maximizar.Text =
            WindowState == FormWindowState.Maximized ? "❐" : "□";
        barra.Controls.Add(minimizar);
        barra.Controls.Add(maximizar);
        barra.Controls.Add(fechar);
        barra.MouseDown += IniciarArraste;
        tituloJanela.MouseDown += IniciarArraste;
        icone.MouseDown += IniciarArraste;
        barra.DoubleClick += (_, _) => AlternarMaximizacao();
        tituloJanela.DoubleClick += (_, _) => AlternarMaximizacao();
        return barra;
    }

    private void AlternarMaximizacao()
    {
        WindowState = WindowState == FormWindowState.Maximized
            ? FormWindowState.Normal : FormWindowState.Maximized;
    }

    private void IniciarArraste(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || e.Clicks > 1) return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1, 0x2, 0);
    }

    private static GraphicsPath RetanguloArredondado(Rectangle r, int raio)
    {
        int d = raio * 2;
        var p = new GraphicsPath();
        p.AddArc(r.Left, r.Top, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Top, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    private static void ArredondarRegiao(Control controle, int raio)
    {
        if (controle.Width <= 0 || controle.Height <= 0) return;
        using var caminho = RetanguloArredondado(
            new Rectangle(0, 0, controle.Width, controle.Height), raio);
        var anterior = controle.Region;
        controle.Region = new Region(caminho);
        anterior?.Dispose();
    }

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();
    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
}
