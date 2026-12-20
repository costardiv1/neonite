// Neonite: relógio de área de trabalho editável, e o programa que também abre o player da barra (Player.cs).
// Cada linha do relógio é uma janelinha presa à área de trabalho
// (por cima do papel de parede, atrás dos programas).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;
using WF = System.Windows.Forms;

[assembly: AssemblyTitle("Neonite")]
[assembly: AssemblyProduct("Neonite")]
[assembly: AssemblyVersion("1.0.0.0")]

static class Win
{
    [StructLayout(LayoutKind.Sequential)] public struct PT { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)] public struct SZ { public int W, H; }
    [StructLayout(LayoutKind.Sequential)] public struct RC { public int L, T, R, B; }
    [StructLayout(LayoutKind.Sequential, Pack = 1)] public struct Mistura { public byte Op, Flags, Alfa, Formato; }
    [StructLayout(LayoutKind.Sequential)]
    public struct BMI { public int Size, W, H; public short Planes, Bits; public int Comp, Img, Px, Py, Used, Imp, Cor; }

    [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr h, IntPtr dc);
    [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr dc, IntPtr o);
    [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr o);
    [DllImport("gdi32.dll")] public static extern IntPtr CreateDIBSection(IntPtr dc, ref BMI b, uint uso, out IntPtr bits, IntPtr sec, uint off);
    [DllImport("user32.dll", SetLastError = true)] public static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, ref PT pos, ref SZ tam, IntPtr src, ref PT origem, int key, ref Mistura m, int flags);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindow(string c, string n);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindowEx(IntPtr pai, IntPtr depois, string c, string n);
    [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RC r);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr depois, int x, int y, int w, int a, uint f);
    [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
    [DllImport("user32.dll")] public static extern bool GetCursorPos(out PT p);
    [DllImport("user32.dll")] public static extern IntPtr SetCapture(IntPtr h);
    [DllImport("user32.dll")] public static extern bool ReleaseCapture();
    [DllImport("user32.dll")] public static extern IntPtr LoadCursor(IntPtr i, IntPtr id);
    [DllImport("user32.dll")] public static extern IntPtr SetCursor(IntPtr c);
    [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int k);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(PT p);
    [DllImport("user32.dll")] public static extern int GetWindowThreadProcessId(IntPtr h, out int pid);
    [DllImport("dwmapi.dll")] public static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int t);

    // Janela dos ícones da área de trabalho: no Progman (Windows 11 atual) ou dentro de um WorkerW.
    public static IntPtr AreaDeTrabalho()
    {
        IntPtr d = FindWindowEx(FindWindow("Progman", null), IntPtr.Zero, "SHELLDLL_DefView", null), w = IntPtr.Zero;
        while (d == IntPtr.Zero && (w = FindWindowEx(IntPtr.Zero, w, "WorkerW", null)) != IntPtr.Zero)
            d = FindWindowEx(w, IntPtr.Zero, "SHELLDLL_DefView", null);
        return d;
    }

    public static bool Nossa(IntPtr h)
    {
        int pid; GetWindowThreadProcessId(h, out pid);
        return pid == Process.GetCurrentProcess().Id;
    }
}

// Janela de uma linha.
class JanelaLinha : WF.NativeWindow
{
    public readonly Linha L;
    readonly Relogio app;
    readonly IntPtr pai;
    Pintura pintura;
    string chave;
    bool arrastando, esticando, mexeu;
    Win.PT inicio;
    Dictionary<Linha, Point> posicoes;
    double tamanho0, largura0, espessura0, tinta0;

    public JanelaLinha(Relogio app, Linha l, IntPtr pai)
    {
        this.app = app; L = l; this.pai = pai;
        CreateHandle(new WF.CreateParams
        {
            Caption = "Neonite", Parent = pai, ClassStyle = 8, Width = 1, Height = 1,   // 8 = aceita clique duplo
            Style = 0x40000000 | 0x04000000,              // filha da área de trabalho
            ExStyle = 0x80000 | 0x80 | 0x08000000         // transparente, fora do Alt+Tab, não rouba o foco
        });
    }

    public Rect Tela   // onde a tinta da linha está na tela
    {
        get { return pintura == null ? Rect.Empty : new Rect(L.X + pintura.Tinta.X, L.Y + pintura.Tinta.Y, pintura.Tinta.Width, pintura.Tinta.Height); }
    }

    public void Atualizar(bool forcar)
    {
        if (Handle == IntPtr.Zero) return;
        var agora = DateTime.Now;
        int moldura = !app.Solto ? 0 : app.Escolhida == L ? 2 : 1;
        string nova = Arte.Resolver(L, app.Clima, agora, app.D.Cidade) + "|" + moldura + "|" + L.Visivel;
        if (!forcar && nova == chave) return;
        chave = nova;
        pintura = L.Visivel ? Arte.Pintar(L, app.Clima, agora, app.D.Cidade, moldura) : null;
        if (pintura == null) { Win.ShowWindow(Handle, 0); return; }
        Mandar();
        Win.ShowWindow(Handle, 8); // mostra sem ativar
        Win.SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, 0x13); // por cima dos ícones
    }

    // A posição escolhida só muda ao arrastar. Com a tela menor por um tempo (jogo, login), a linha encosta
    // na borda e depois volta para o lugar.
    Win.PT Canto(bool arrastada)
    {
        Win.RC r; Win.GetWindowRect(pai, out r);
        // Nunca deixa a linha sumir de vez para fora da tela.
        var t = WF.SystemInformation.VirtualScreen;
        double x = Math.Max(t.Left + 24 - pintura.Tinta.Right, Math.Min(t.Right - 24 - pintura.Tinta.Left, L.X));
        double y = Math.Max(t.Top + 12 - pintura.Tinta.Bottom, Math.Min(t.Bottom - 12 - pintura.Tinta.Top, L.Y));
        if (arrastada) { L.X = x; L.Y = y; }
        return new Win.PT { X = (int)Math.Floor(x + pintura.Area.X) - r.L, Y = (int)Math.Floor(y + pintura.Area.Y) - r.T };
    }

    void Mandar()
    {
        var pos = Canto(false);
        var bmp = Foto(pintura);
        int w = bmp.PixelWidth, h = bmp.PixelHeight;
        IntPtr tela = Win.GetDC(IntPtr.Zero), mem = Win.CreateCompatibleDC(tela), bits;
        var bi = new Win.BMI { Size = 40, W = w, H = -h, Planes = 1, Bits = 32 };
        IntPtr dib = Win.CreateDIBSection(tela, ref bi, 0, out bits, IntPtr.Zero, 0);
        if (dib == IntPtr.Zero) { Win.DeleteDC(mem); Win.ReleaseDC(IntPtr.Zero, tela); return; }
        bmp.CopyPixels(new Int32Rect(0, 0, w, h), bits, w * h * 4, w * 4);
        IntPtr antigo = Win.SelectObject(mem, dib);
        var tam = new Win.SZ { W = w, H = h }; var zero = new Win.PT();
        var m = new Win.Mistura { Alfa = 255, Formato = 1 };
        Win.UpdateLayeredWindow(Handle, tela, ref pos, ref tam, mem, ref zero, 0, ref m, 2);
        Win.SelectObject(mem, antigo); Win.DeleteObject(dib); Win.DeleteDC(mem); Win.ReleaseDC(IntPtr.Zero, tela);
    }

    public static RenderTargetBitmap Foto(Pintura p)
    {
        var pai = new ContainerVisual { Offset = new Vector(-Math.Floor(p.Area.X), -Math.Floor(p.Area.Y)) };
        pai.Children.Add(p.Imagem);
        var raiz = new ContainerVisual();
        raiz.Children.Add(pai);
        var b = new RenderTargetBitmap(Math.Max(1, (int)Math.Ceiling(p.Area.Width) + 1), Math.Max(1, (int)Math.Ceiling(p.Area.Height) + 1), 96, 96, PixelFormats.Pbgra32);
        b.Render(raiz);
        return b;
    }

    public void SoMover()
    {
        if (pintura == null) return;
        var p = Canto(true);
        Win.SetWindowPos(Handle, IntPtr.Zero, p.X, p.Y, 0, 0, 0x15);
    }

    protected override void WndProc(ref WF.Message m)
    {
        try { if (Tratar(ref m)) return; }
        catch (Exception e) { Relogio.Registrar(e); }
        base.WndProc(ref m);
    }

    bool Tratar(ref WF.Message m)
    {
        Win.PT c;
        switch (m.Msg)
        {
            case 0x21: m.Result = (IntPtr)3; return true;      // clicar aqui não tira o foco de ninguém
            case 0x20:                                         // cursor
                Win.SetCursor(Win.LoadCursor(IntPtr.Zero, (IntPtr)(!app.Solto ? 32512 : NaAlca() ? 32642 : 32646)));
                m.Result = (IntPtr)1; return true;
            case 0x201:
                if (!app.Solto) return true;
                esticando = NaAlca(); arrastando = !esticando; mexeu = false;
                Win.GetCursorPos(out inicio); Win.SetCapture(Handle);
                app.Escolher(L);
                posicoes = app.D.Linhas.ToDictionary(l => l, l => new Point(l.X, l.Y));
                tamanho0 = L.Tamanho; largura0 = L.Largura; espessura0 = L.Espessura; tinta0 = Math.Max(1, pintura.Tinta.Width);
                return true;
            case 0x200:
                if (!arrastando && !esticando) return true;
                Win.GetCursorPos(out c);
                double dx = c.X - inicio.X, dy = c.Y - inicio.Y;
                if (!mexeu && Math.Abs(dx) + Math.Abs(dy) < 3) return true;
                mexeu = true;
                if (esticando) Esticar(dx, dy); else Arrastar(dx, dy);
                return true;
            case 0x202:
                if (arrastando || esticando) Win.ReleaseCapture();
                return true;
            case 0x215:                                        // perdeu o mouse: terminou
                if ((arrastando || esticando) && mexeu) app.Mudou(null);
                arrastando = esticando = false;
                return true;
            case 0x203: app.AbrirEditor(L); return true;       // clique duplo
            case 0x20A:
                if (!app.Solto) return false;
                double f = (short)((long)m.WParam >> 16) > 0 ? 1.04 : 1 / 1.04;
                if (app.D.MoverJunto) app.EscalarTudo(f); else { Aumentar(f); app.Mudou(L); }
                return true;
            case 0x204: return true;
            case 0x205: app.Escolher(L); app.AbrirMenu(L); return true;
        }
        return false;
    }

    bool NaAlca()
    {
        if (pintura == null) return false;
        Win.PT c; Win.GetCursorPos(out c);
        var t = Tela;
        return Math.Abs(c.X - (t.Right + 8)) <= 9 && Math.Abs(c.Y - (t.Bottom + 8)) <= 9;
    }

    void Arrastar(double dx, double dy)
    {
        if (app.D.MoverJunto)
        {
            foreach (var j in app.Janelas) { var p = posicoes[j.L]; j.L.X = p.X + dx; j.L.Y = p.Y + dy; j.SoMover(); }
        }
        else
        {
            var p = posicoes[L];
            L.X = p.X + dx; L.Y = p.Y + dy;
            if (Win.GetAsyncKeyState(0x12) >= 0) Encostar(); // segurando Alt, move sem encostar
            SoMover();
        }
        app.Moveu(L);
    }

    // Alinha sozinho quando a borda ou o centro chega perto do de outra linha.
    void Encostar()
    {
        var a = Tela; double mx = 7, my = 7, sx = 0, sy = 0;
        foreach (var j in app.Janelas)
        {
            var b = j.Tela;
            if (j == this || b.IsEmpty) continue;
            foreach (var d in new[] { b.Left - a.Left, b.Right - a.Right, b.Left + b.Width / 2 - a.Left - a.Width / 2 }) if (Math.Abs(d) < mx) { mx = Math.Abs(d); sx = d; }
            foreach (var d in new[] { b.Top - a.Top, b.Bottom - a.Bottom, b.Top + b.Height / 2 - a.Top - a.Height / 2 }) if (Math.Abs(d) < my) { my = Math.Abs(d); sy = d; }
        }
        L.X += sx; L.Y += sy;
    }

    void Esticar(double dx, double dy)
    {
        if (L.Tipo == "traco")
        {
            L.Largura = Math.Max(1, Math.Min(4000, largura0 + dx));
            L.Espessura = Math.Max(1, Math.Min(2000, espessura0 + dy));
        }
        else
        {
            double f = Math.Max(0.05, 1 + (L.Alinhamento == "centro" ? 2 : L.Alinhamento == "direita" ? -1 : 1) * dx / tinta0);
            if (L.Alinhamento == "direita") f = Math.Max(0.05, 1 + dy / Math.Max(1, tamanho0));
            L.Tamanho = Math.Max(8, Math.Min(800, tamanho0 * f));
            if (largura0 > 0) L.Largura = largura0 * L.Tamanho / tamanho0;
        }
        Atualizar(true);
        app.Moveu(L);
    }

    void Aumentar(double f)
    {
        if (L.Tipo == "traco") { L.Largura = Math.Max(1, L.Largura * f); return; }
        double novo = Math.Max(8, Math.Min(800, L.Tamanho * f));
        if (L.Largura > 0) L.Largura *= novo / L.Tamanho;
        L.Tamanho = novo;
    }
}

class Relogio : Application
{
    public static readonly string Pasta = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
    static readonly string Arquivo = Path.Combine(Pasta, "neonite.json"), Cache = Path.Combine(Pasta, "clima.json");
    const string ChaveInicio = @"Software\Microsoft\Windows\CurrentVersion\Run", NomeInicio = "Neonite";

    public Dados D;
    public Clima Clima;
    public readonly List<JanelaLinha> Janelas = new List<JanelaLinha>();
    public Linha Escolhida;
    Editor editor;
    Player player;
    Window apoio;   // janelinha invisível que segura o menu
    IntPtr pai;
    string estado;
    readonly Stack<string> voltar = new Stack<string>();
    DispatcherTimer guardar, previsao;

    public bool Solto { get { return editor != null || !D.Travado; } }
    public bool PodeVoltar { get { return voltar.Count > 0 || (guardar != null && guardar.IsEnabled); } }

    [STAThread]
    static void Main(string[] args)
    {
        Letras.Carregar(Path.Combine(Pasta, "fontes"));
        if (args.Length >= 3 && args[0] == "--previa") { Previa(args); return; }
        bool novo;
        using (var unico = new Mutex(true, "Neonite", out novo))
        using (var chamar = new EventWaitHandle(false, EventResetMode.AutoReset, "Neonite.Abrir"))
        {
            // Reabrindo depois que o Explorer reiniciou: espera o anterior sair.
            if (!novo && args.Contains("--restart"))
                try { novo = unico.WaitOne(10000); } catch (AbandonedMutexException) { novo = true; }
            if (!novo) { chamar.Set(); return; } // já está aberto: só mostra o editor
            var app = new Relogio { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            app.DispatcherUnhandledException += (s, e) => { Registrar(e.Exception); e.Handled = true; };
            app.Startup += (s, e) => app.Iniciar();
            ThreadPool.RegisterWaitForSingleObject(chamar, (s, t) => app.Dispatcher.BeginInvoke((Action)(() => app.AbrirEditor(null))), null, -1, false);
            app.Run();
        }
    }

    public static void Registrar(Exception e)
    {
        try
        {
            string f = Path.Combine(Pasta, "erros.log");
            if (File.Exists(f) && new FileInfo(f).Length > 200000) File.Delete(f);
            File.AppendAllText(f, DateTime.Now + "  " + e + "\r\n");
        }
        catch { }
    }

    void Iniciar()
    {
        Lang.Set(Prefs.Language);
        Resources.MergedDictionaries.Add((ResourceDictionary)XamlReader.Parse(Theme.MenuStyles));
        Theme.Load();
        bool primeira = !File.Exists(Arquivo);
        try { if (!primeira) D = Dados.Ler(File.ReadAllText(Arquivo, Encoding.UTF8)); }
        catch (Exception e)
        {
            // Arquivo estragado: guarda uma cópia e começa do estilo padrão.
            Registrar(e);
            try { File.Copy(Arquivo, Arquivo + ".estragado", true); } catch { }
        }
        if (D == null) D = new Dados { Linhas = Estilos.Criar(Estilos.Nomes[0], WF.Screen.PrimaryScreen.Bounds.Height) };
        estado = D.Escrever();
        try { if (File.Exists(Cache)) Clima = Clima.Ler(File.ReadAllText(Cache), File.GetLastWriteTime(Cache)); } catch { }

        guardar = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        guardar.Tick += (s, e) => Guardar();

        Montar();
        var segundo = new DispatcherTimer(DispatcherPriority.Normal);
        segundo.Tick += (s, e) =>
        {
            segundo.Interval = TimeSpan.FromMilliseconds(1005 - DateTime.Now.Millisecond);
            // O Explorer pode reiniciar e levar a área de trabalho junto.
            if (pai == IntPtr.Zero || !Win.IsWindow(pai)) Montar(); else foreach (var j in Janelas) j.Atualizar(false);
        };
        segundo.Start();
        SystemEvents.DisplaySettingsChanged += (s, e) => Dispatcher.BeginInvoke((Action)Redesenhar);

        previsao = new DispatcherTimer { Interval = TimeSpan.FromMinutes(20) };
        previsao.Tick += (s, e) => BuscarClima();
        previsao.Start();
        BuscarClima();
        player = new Player(this);
        player.Begin();
        if (primeira || D.Linhas.All(l => !l.Visivel)) AbrirEditor(null);
    }

    public void Montar()
    {
        foreach (var j in Janelas) if (Win.IsWindow(j.Handle)) j.DestroyHandle();
        Janelas.Clear();
        pai = Win.AreaDeTrabalho();
        if (pai == IntPtr.Zero) return; // tenta de novo no próximo segundo
        if (!Prefs.On(Prefs.Clock)) return;
        foreach (var l in D.Linhas) Janelas.Add(new JanelaLinha(this, l, pai));
        Redesenhar();
    }

    public void Redesenhar() { foreach (var j in Janelas) j.Atualizar(true); }

    // --- mudanças -------------------------------------------------------

    public void Mudou(Linha l)
    {
        if (l != null) foreach (var j in Janelas) if (j.L == l) j.Atualizar(true);
        guardar.Stop(); guardar.Start();
        if (editor != null) editor.Sincronizar();
    }

    public void Moveu(Linha l) { if (editor != null) editor.Sincronizar(); }

    void Guardar()
    {
        guardar.Stop();
        string novo = D.Escrever();
        if (novo == estado) return;
        voltar.Push(estado);
        estado = novo;
        Gravar();
        if (editor != null) editor.Sincronizar();
    }

    void Gravar()
    {
        try
        {
            string tmp = Arquivo + ".tmp";
            File.WriteAllText(tmp, estado, new UTF8Encoding(false));
            if (File.Exists(Arquivo)) File.Replace(tmp, Arquivo, null); else File.Move(tmp, Arquivo);
        }
        catch (Exception e) { Registrar(e); }
    }

    public void Desfazer()
    {
        Guardar();
        if (voltar.Count == 0) return;
        int i = D.Linhas.IndexOf(Escolhida);
        estado = voltar.Pop();
        D = Dados.Ler(estado);
        Gravar();
        Trocar(i);
    }

    public void AplicarEstilo(string nome)
    {
        Guardar();
        D.Linhas = Estilos.Criar(nome, WF.Screen.PrimaryScreen.Bounds.Height);
        Trocar(0);
        Guardar();
    }

    void Trocar(int i)
    {
        Escolhida = D.Linhas.Count == 0 ? null : D.Linhas[Math.Max(0, Math.Min(D.Linhas.Count - 1, i))];
        Montar();
        if (editor != null) editor.Recarregar();
    }

    public void Adicionar(Linha l, int onde)
    {
        D.Linhas.Insert(onde, l);
        Trocar(onde);
        Mudou(null);
    }

    public void Excluir(Linha l)
    {
        int i = D.Linhas.IndexOf(l);
        if (i < 0) return;
        D.Linhas.RemoveAt(i);
        Trocar(i);
        Mudou(null);
    }

    public void EscalarTudo(double f)
    {
        var v = Janelas.Where(j => !j.Tela.IsEmpty).Select(j => j.Tela).ToList();
        if (v.Count == 0) return;
        double x = v.Min(r => r.Left), y = v.Min(r => r.Top);
        foreach (var l in D.Linhas)
        {
            l.X = x + (l.X - x) * f; l.Y = y + (l.Y - y) * f;
            l.Tamanho *= f; l.Largura *= f; l.Espessura *= f;
        }
        Redesenhar();
        Mudou(null);
    }

    public void Escolher(Linha l)
    {
        if (Escolhida == l) return;
        var antes = Escolhida;
        Escolhida = l;
        foreach (var j in Janelas) if (j.L == l || j.L == antes) j.Atualizar(false);
        if (editor != null) editor.Recarregar();
    }

    public void AbrirEditor(Linha l)
    {
        if (!Prefs.On(Prefs.Clock)) { Prefs.Set(Prefs.Clock, true); Montar(); } // não dá para editar sem ver
        if (l != null) Escolher(l);
        if (Escolhida == null) Escolhida = D.Linhas.FirstOrDefault();
        if (editor == null)
        {
            editor = new Editor(this);
            editor.Closed += (s, e) => { editor = null; Guardar(); Redesenhar(); };
            editor.Show();
            Redesenhar();
        }
        if (editor.WindowState == WindowState.Minimized) editor.WindowState = WindowState.Normal;
        editor.Activate();
    }

    public void AbrirMenu(Linha l)
    {
        if (apoio == null)
        {
            apoio = new Window
            {
                Width = 1, Height = 1, Left = -30000, Top = -30000, WindowStyle = WindowStyle.None, AllowsTransparency = true, Opacity = 0,
                ShowInTaskbar = false, ShowActivated = false, Title = "Neonite", ResizeMode = ResizeMode.NoResize
            };
            apoio.Show();
        }
        var menu = CriarMenu(l);
        menu.PlacementTarget = apoio;
        menu.Placement = System.Windows.Controls.Primitives.PlacementMode.MousePoint;
        ClickAway.Watch(menu);
        Win.SetForegroundWindow(new System.Windows.Interop.WindowInteropHelper(apoio).Handle);
        menu.IsOpen = true;
    }

    ContextMenu CriarMenu(Linha l)
    {
        Theme.Load();
        var menu = new ContextMenu();
        Tema.Item(menu, "Editar relógio…", () => AbrirEditor(l));
        menu.Items.Add(new Separator());
        Tema.Item(menu, "Esconder esta linha", () => { l.Visivel = false; Mudou(l); if (editor != null) editor.Recarregar(); });
        Tema.Marca(menu, "Travado no lugar", D.Travado, v => { D.Travado = v; Redesenhar(); Mudou(null); });
        Tema.Marca(menu, "Mover tudo junto", D.MoverJunto, v => { D.MoverJunto = v; Mudou(null); });
        var estilos = new MenuItem { Header = Lang.T("Estilo pronto") };
        foreach (string n in Estilos.Nomes) { string nome = n; Tema.Item(estilos, nome, () => AplicarEstilo(nome)); }
        menu.Items.Add(estilos);
        if (PodeVoltar) Tema.Item(menu, "Desfazer", Desfazer);
        menu.Items.Add(new Separator());
        var outros = new MenuItem { Header = Lang.T("Player e avisos") };
        Player.AddOptions(outros);
        menu.Items.Add(outros);
        Tema.Marca(menu, "Mostrar o relógio", true, v => { Prefs.Set(Prefs.Clock, v); Montar(); });
        menu.Items.Add(new Separator());
        Tema.Marca(menu, "Iniciar com o Windows", IniciaComWindows, v => IniciaComWindows = v);
        menu.Items.Add(player.LanguageMenu());
        Tema.Item(menu, "Fechar Neonite", Fechar);
        return menu;
    }

    public void MudouIdioma()
    {
        Redesenhar();
        if (editor == null) return;
        // O editor é montado de novo, no mesmo lugar, com os textos novos.
        double x = editor.Left, y = editor.Top;
        editor.Close();
        AbrirEditor(null);
        editor.Left = x; editor.Top = y;
    }

    public void Fechar()
    {
        Guardar();
        player.Stop();
        foreach (var j in Janelas) j.DestroyHandle();
        Shutdown();
    }

    // O Explorer reiniciou e levou as janelas da barra junto. Chamado de outra linha de execução.
    public void Reiniciar()
    {
        Dispatcher.Invoke((Action)Guardar, TimeSpan.FromSeconds(2));
        Process.Start(Assembly.GetExecutingAssembly().Location, "--restart");
        Environment.Exit(0);
    }

    public bool IniciaComWindows
    {
        get { using (var k = Registry.CurrentUser.OpenSubKey(ChaveInicio)) return k != null && k.GetValue(NomeInicio) != null; }
        set
        {
            using (var k = Registry.CurrentUser.CreateSubKey(ChaveInicio))
                if (value) k.SetValue(NomeInicio, "\"" + Assembly.GetExecutingAssembly().Location + "\""); else k.DeleteValue(NomeInicio, false);
        }
    }

    // --- clima (open-meteo.com, gratuito e sem cadastro) -------------------

    static Task<string> Baixar(string url)
    {
        return Task.Factory.StartNew(() =>
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using (var w = new WebClient { Encoding = Encoding.UTF8 }) return w.DownloadString(url);
        });
    }

    async void BuscarClima()
    {
        if (D.Latitude == 0 && D.Longitude == 0) return;
        double lat = D.Latitude, lon = D.Longitude;
        var inv = CultureInfo.InvariantCulture;
        try
        {
            string json = await Baixar("https://api.open-meteo.com/v1/forecast?latitude=" + lat.ToString(inv) + "&longitude=" + lon.ToString(inv) +
                "&current=temperature_2m,apparent_temperature,weather_code,is_day&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max&timezone=auto&forecast_days=1");
            var c = Clima.Ler(json, DateTime.Now);
            if (lat != D.Latitude || lon != D.Longitude) return; // trocou de cidade no meio do caminho
            Clima = c;
            previsao.Interval = TimeSpan.FromMinutes(20);
            File.WriteAllText(Cache, json);
            Redesenhar();
            if (editor != null) editor.Sincronizar();
        }
        catch (Exception) { previsao.Interval = TimeSpan.FromMinutes(1); } // sem internet: tenta logo mais
    }

    // Devolve o nome encontrado, ou null se a cidade não existe.
    public async Task<string> TrocarCidade(string nome)
    {
        string json = await Baixar("https://geocoding-api.open-meteo.com/v1/search?count=1&language=" + (Array.IndexOf(new[] { "ja", "ko", "zh" }, Lang.Code) < 0 ? Lang.Code : "en") + "&name=" + Uri.EscapeDataString(nome));
        var d = (Dictionary<string, object>)new JavaScriptSerializer().DeserializeObject(json);
        object r;
        if (!d.TryGetValue("results", out r) || ((object[])r).Length == 0) return null;
        var c = (Dictionary<string, object>)((object[])r)[0];
        D.Cidade = (string)c["name"];
        D.Latitude = Convert.ToDouble(c["latitude"], CultureInfo.InvariantCulture);
        D.Longitude = Convert.ToDouble(c["longitude"], CultureInfo.InvariantCulture);
        Clima = null;
        Redesenhar();
        Mudou(null);
        BuscarClima();
        object uf;
        return D.Cidade + (c.TryGetValue("admin1", out uf) ? ", " + uf : "");
    }

    // --previa fundo.png saida.png [estilo | --editor]: desenha numa imagem, sem mexer na tela.
    static void Previa(string[] a)
    {
        var app = new Relogio { D = new Dados { Linhas = Estilos.Criar(a.Length > 3 ? a[3] : "", 1080), Cidade = "São Paulo" } };
        app.Clima = new Clima { Agora = 27.8, Sensacao = 31, Max = 31, Min = 21, Codigo = 96, Chuva = 88, Hora = DateTime.Now };
        BitmapSource foto;
        if (a.Length > 3 && a[3] == "--editor")
        {
            app.guardar = new DispatcherTimer();
            app.Escolhida = app.D.Linhas[4];
            var e = new Editor(app);
            var c = (FrameworkElement)e.Content; e.Content = null;
            var caixa = new Border { Resources = Tema.Estilo, Child = c, Background = e.Background, Width = e.Width - 16, Height = e.Height - 39 };
            System.Windows.Documents.TextElement.SetFontFamily(caixa, e.FontFamily); System.Windows.Documents.TextElement.SetFontSize(caixa, e.FontSize);
            System.Windows.Documents.TextElement.SetForeground(caixa, e.Foreground);
            caixa.Measure(new Size(caixa.Width, caixa.Height)); caixa.Arrange(new Rect(0, 0, caixa.Width, caixa.Height)); caixa.UpdateLayout();
            app.Dispatcher.Invoke((Action)(() => { }), DispatcherPriority.ApplicationIdle);
            var r = new RenderTargetBitmap((int)caixa.Width, (int)caixa.Height, 96, 96, PixelFormats.Pbgra32); r.Render(caixa); foto = r;
        }
        else
        {
            var fundo = new BitmapImage(new Uri(Path.GetFullPath(a[1])));
            var v = new DrawingVisual();
            using (var d = v.RenderOpen())
            {
                d.DrawImage(fundo, new Rect(0, 0, fundo.PixelWidth, fundo.PixelHeight));
                foreach (var l in app.D.Linhas)
                {
                    var p = Arte.Pintar(l, app.Clima, DateTime.Now, app.D.Cidade, 0);
                    if (p == null) continue;
                    var b = JanelaLinha.Foto(p);
                    d.DrawImage(b, new Rect(Math.Floor(l.X + p.Area.X), Math.Floor(l.Y + p.Area.Y), b.PixelWidth, b.PixelHeight));
                }
            }
            var r = new RenderTargetBitmap(fundo.PixelWidth, fundo.PixelHeight, 96, 96, PixelFormats.Pbgra32); r.Render(v); foto = r;
        }
        var png = new PngBitmapEncoder(); png.Frames.Add(BitmapFrame.Create(foto));
        using (var f = File.Create(a[2])) png.Save(f);
    }
}
