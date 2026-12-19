// Janela "Editar relógio": lista de linhas à esquerda, ajustes da linha escolhida à direita. Tudo muda na hora.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using WF = System.Windows.Forms;

static class Tema
{
    public static readonly FontFamily Icones = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets");
    public static Brush P(string hex) { var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)); b.Freeze(); return b; }

    const string Xaml = @"
<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
  <SolidColorBrush x:Key='Card' Color='#FF2A2A2C'/>
  <SolidColorBrush x:Key='Campo' Color='#FF2E2E31'/>
  <SolidColorBrush x:Key='Borda' Color='#FF48484D'/>
  <SolidColorBrush x:Key='Sobre' Color='#FF3A3A3E'/>
  <SolidColorBrush x:Key='Texto' Color='#FFF2F2F2'/>
  <SolidColorBrush x:Key='Fraco' Color='#FFB0B0B6'/>
  <SolidColorBrush x:Key='Cor' Color='#FFFCEE0A'/>
  <Style x:Key='Foco'><Setter Property='Control.Template'><Setter.Value><ControlTemplate><Rectangle Stroke='White' StrokeThickness='1.5' RadiusX='5' RadiusY='5' Margin='-2'/></ControlTemplate></Setter.Value></Setter></Style>
  <Style TargetType='ContextMenu'>
    <Setter Property='FontFamily' Value='Segoe UI Variable Text, Segoe UI'/><Setter Property='FontSize' Value='13'/>
    <Setter Property='Foreground' Value='{StaticResource Texto}'/><Setter Property='HasDropShadow' Value='False'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ContextMenu'>
      <Border Background='{StaticResource Card}' BorderBrush='{StaticResource Borda}' BorderThickness='1' CornerRadius='8' Padding='3'><ItemsPresenter/></Border>
    </ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style TargetType='MenuItem'>
    <Setter Property='Foreground' Value='{StaticResource Texto}'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='MenuItem'>
      <Grid>
        <Border x:Name='B' Background='Transparent' CornerRadius='4' Padding='10,7,18,8' Margin='1'>
          <DockPanel>
            <TextBlock x:Name='C' DockPanel.Dock='Left' Width='24' Text='&#xE73E;' Visibility='Collapsed' FontFamily='Segoe Fluent Icons, Segoe MDL2 Assets' FontSize='12' VerticalAlignment='Center'/>
            <TextBlock x:Name='A' DockPanel.Dock='Right' Margin='18,0,-8,0' Text='&#xE76C;' Visibility='Collapsed' FontFamily='Segoe Fluent Icons, Segoe MDL2 Assets' FontSize='10' VerticalAlignment='Center'/>
            <ContentPresenter ContentSource='Header' VerticalAlignment='Center'/>
          </DockPanel>
        </Border>
        <Popup x:Name='PART_Popup' IsOpen='{Binding IsSubmenuOpen, RelativeSource={RelativeSource TemplatedParent}}' Placement='Right' HorizontalOffset='3' AllowsTransparency='True' Focusable='False'>
          <Border Background='{StaticResource Card}' BorderBrush='{StaticResource Borda}' BorderThickness='1' CornerRadius='8' Padding='3'><ItemsPresenter/></Border>
        </Popup>
      </Grid>
      <ControlTemplate.Triggers>
        <Trigger Property='HasItems' Value='True'><Setter TargetName='A' Property='Visibility' Value='Visible'/></Trigger>
        <Trigger Property='IsCheckable' Value='True'><Setter TargetName='C' Property='Visibility' Value='Hidden'/></Trigger>
        <Trigger Property='IsChecked' Value='True'><Setter TargetName='C' Property='Visibility' Value='Visible'/></Trigger>
        <Trigger Property='IsHighlighted' Value='True'><Setter TargetName='B' Property='Background' Value='{StaticResource Sobre}'/></Trigger>
      </ControlTemplate.Triggers>
    </ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style x:Key='{x:Static MenuItem.SeparatorStyleKey}' TargetType='Separator'>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Separator'><Border Height='1' Margin='-3,3' Background='{StaticResource Borda}'/></ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style TargetType='ScrollBar'>
    <Setter Property='Width' Value='10'/><Setter Property='MinWidth' Value='0'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ScrollBar'>
      <Track x:Name='PART_Track' IsDirectionReversed='True' Margin='0,4'><Track.Thumb><Thumb><Thumb.Template>
        <ControlTemplate TargetType='Thumb'><Border CornerRadius='3' Margin='2,0' Background='#FF6A6A70'/></ControlTemplate>
      </Thumb.Template></Thumb></Track.Thumb></Track>
    </ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style TargetType='ToolTip'>
    <Setter Property='Foreground' Value='{StaticResource Texto}'/><Setter Property='HasDropShadow' Value='False'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ToolTip'>
      <Border Background='{StaticResource Card}' BorderBrush='{StaticResource Borda}' BorderThickness='1' CornerRadius='4' Padding='8,5,8,6'><ContentPresenter/></Border>
    </ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style TargetType='Button'>
    <Setter Property='Foreground' Value='{StaticResource Texto}'/><Setter Property='Background' Value='{StaticResource Campo}'/>
    <Setter Property='Padding' Value='12,5,12,6'/><Setter Property='FocusVisualStyle' Value='{StaticResource Foco}'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'>
      <Border x:Name='B' Background='{TemplateBinding Background}' BorderBrush='{StaticResource Borda}' BorderThickness='1' CornerRadius='4' Padding='{TemplateBinding Padding}'>
        <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/></Border>
      <ControlTemplate.Triggers>
        <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='B' Property='BorderBrush' Value='#FF8A8A90'/></Trigger>
        <Trigger Property='IsPressed' Value='True'><Setter TargetName='B' Property='Opacity' Value='0.7'/></Trigger>
        <Trigger Property='IsEnabled' Value='False'><Setter TargetName='B' Property='Opacity' Value='0.4'/></Trigger>
      </ControlTemplate.Triggers>
    </ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style TargetType='TextBox'>
    <Setter Property='Foreground' Value='{StaticResource Texto}'/><Setter Property='CaretBrush' Value='{StaticResource Texto}'/><Setter Property='SelectionBrush' Value='#FF6E8CFF'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='TextBox'>
      <Border x:Name='B' Background='{StaticResource Campo}' BorderBrush='{StaticResource Borda}' BorderThickness='1' CornerRadius='4' Padding='6,5,6,6'><ScrollViewer x:Name='PART_ContentHost'/></Border>
      <ControlTemplate.Triggers><Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='B' Property='BorderBrush' Value='{StaticResource Cor}'/></Trigger></ControlTemplate.Triggers>
    </ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style TargetType='CheckBox'>
    <Setter Property='Foreground' Value='{StaticResource Texto}'/><Setter Property='FocusVisualStyle' Value='{StaticResource Foco}'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='CheckBox'>
      <DockPanel Background='Transparent'>
        <Border x:Name='B' DockPanel.Dock='Left' Width='18' Height='18' CornerRadius='4' BorderThickness='1' BorderBrush='#FF8A8A90' Background='{StaticResource Campo}' VerticalAlignment='Center'>
          <TextBlock x:Name='V' Text='&#xE73E;' FontFamily='Segoe Fluent Icons, Segoe MDL2 Assets' FontSize='12' Foreground='Black' Visibility='Hidden' HorizontalAlignment='Center' VerticalAlignment='Center'/>
        </Border>
        <ContentPresenter Margin='9,0,0,1' VerticalAlignment='Center'/>
      </DockPanel>
      <ControlTemplate.Triggers>
        <Trigger Property='IsChecked' Value='True'><Setter TargetName='V' Property='Visibility' Value='Visible'/><Setter TargetName='B' Property='Background' Value='{StaticResource Cor}'/><Setter TargetName='B' Property='BorderBrush' Value='{StaticResource Cor}'/></Trigger>
      </ControlTemplate.Triggers>
    </ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style x:Key='Vazio' TargetType='RepeatButton'><Setter Property='Focusable' Value='False'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate></Setter.Value></Setter></Style>
  <Style TargetType='Slider'>
    <Setter Property='Height' Value='24'/><Setter Property='IsMoveToPointEnabled' Value='True'/><Setter Property='FocusVisualStyle' Value='{StaticResource Foco}'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Slider'>
      <Grid Background='Transparent'>
        <Border Height='4' CornerRadius='2' Background='{StaticResource Borda}' VerticalAlignment='Center' Margin='2,0'/>
        <Track x:Name='PART_Track'>
          <Track.DecreaseRepeatButton><RepeatButton Style='{StaticResource Vazio}' Command='Slider.DecreaseLarge'/></Track.DecreaseRepeatButton>
          <Track.IncreaseRepeatButton><RepeatButton Style='{StaticResource Vazio}' Command='Slider.IncreaseLarge'/></Track.IncreaseRepeatButton>
          <Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType='Thumb'><Ellipse Width='16' Height='16' Fill='{StaticResource Cor}' Stroke='{StaticResource Card}' StrokeThickness='3'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
        </Track>
      </Grid>
    </ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style TargetType='ComboBox'>
    <Setter Property='Foreground' Value='{StaticResource Texto}'/><Setter Property='MaxDropDownHeight' Value='380'/><Setter Property='FocusVisualStyle' Value='{StaticResource Foco}'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ComboBox'>
      <Grid>
        <ToggleButton Focusable='False' ClickMode='Press' IsChecked='{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'>
          <ToggleButton.Template><ControlTemplate TargetType='ToggleButton'>
            <Border x:Name='B' Background='{StaticResource Campo}' BorderBrush='{StaticResource Borda}' BorderThickness='1' CornerRadius='4'>
              <TextBlock Text='&#xE70D;' FontFamily='Segoe Fluent Icons, Segoe MDL2 Assets' FontSize='10' Foreground='{StaticResource Fraco}' HorizontalAlignment='Right' VerticalAlignment='Center' Margin='0,0,10,0'/></Border>
            <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='B' Property='BorderBrush' Value='#FF8A8A90'/></Trigger></ControlTemplate.Triggers>
          </ControlTemplate></ToggleButton.Template>
        </ToggleButton>
        <ContentPresenter IsHitTestVisible='False' Content='{TemplateBinding SelectionBoxItem}' Margin='9,5,28,6' VerticalAlignment='Center'/>
        <Popup x:Name='PART_Popup' IsOpen='{TemplateBinding IsDropDownOpen}' Placement='Bottom' AllowsTransparency='True' Focusable='False'>
          <Border Background='{StaticResource Card}' BorderBrush='{StaticResource Borda}' BorderThickness='1' CornerRadius='6' Padding='3' Margin='0,2,0,0' MinWidth='{TemplateBinding ActualWidth}' MaxHeight='{TemplateBinding MaxDropDownHeight}'>
            <ScrollViewer><ItemsPresenter/></ScrollViewer></Border>
        </Popup>
      </Grid>
    </ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style TargetType='ComboBoxItem'>
    <Setter Property='Foreground' Value='{StaticResource Texto}'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ComboBoxItem'>
      <Border x:Name='B' Background='Transparent' CornerRadius='4' Padding='8,5,12,6'><ContentPresenter/></Border>
      <ControlTemplate.Triggers><Trigger Property='IsHighlighted' Value='True'><Setter TargetName='B' Property='Background' Value='{StaticResource Sobre}'/></Trigger>
      <Trigger Property='IsSelected' Value='True'><Setter TargetName='B' Property='Background' Value='{StaticResource Borda}'/></Trigger>
      <Trigger Property='IsEnabled' Value='False'><Setter Property='Foreground' Value='{StaticResource Fraco}'/></Trigger></ControlTemplate.Triggers>
    </ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style TargetType='ListBox'>
    <Setter Property='Background' Value='Transparent'/><Setter Property='BorderThickness' Value='0'/><Setter Property='ScrollViewer.HorizontalScrollBarVisibility' Value='Disabled'/>
    <Setter Property='HorizontalContentAlignment' Value='Stretch'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ListBox'><ScrollViewer Focusable='False'><ItemsPresenter/></ScrollViewer></ControlTemplate></Setter.Value></Setter>
  </Style>
  <Style TargetType='ListBoxItem'>
    <Setter Property='Foreground' Value='{StaticResource Texto}'/><Setter Property='FocusVisualStyle' Value='{StaticResource Foco}'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ListBoxItem'>
      <Border x:Name='B' Background='Transparent' CornerRadius='5' Margin='0,1' Padding='4,5,8,6'><ContentPresenter/></Border>
      <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='B' Property='Background' Value='{StaticResource Campo}'/></Trigger>
      <Trigger Property='IsSelected' Value='True'><Setter TargetName='B' Property='Background' Value='{StaticResource Borda}'/></Trigger></ControlTemplate.Triggers>
    </ControlTemplate></Setter.Value></Setter>
  </Style>
</ResourceDictionary>";

    public static void Carregar(Application a) { a.Resources = (ResourceDictionary)XamlReader.Parse(Xaml); }

    public static void Item(ItemsControl onde, string texto, Action acao)
    {
        var i = new MenuItem { Header = texto };
        // Espera o menu fechar antes de agir, para uma janela nova não nascer atrás dele.
        i.Click += (s, e) => { e.Handled = true; i.Dispatcher.BeginInvoke(acao, DispatcherPriority.Background); };
        onde.Items.Add(i);
    }

    public static void Marca(ItemsControl onde, string texto, bool ligado, Action<bool> acao)
    {
        var i = new MenuItem { Header = texto, IsCheckable = true, IsChecked = ligado };
        i.Click += (s, e) => { e.Handled = true; acao(i.IsChecked); };
        onde.Items.Add(i);
    }
}

// Fecha o menu quando o clique é em outro programa ou na área de trabalho.
static class CliqueFora
{
    public static void Vigiar(ContextMenu menu)
    {
        IntPtr frente = IntPtr.Zero;
        var t = new DispatcherTimer(DispatcherPriority.Input) { Interval = TimeSpan.FromMilliseconds(30) };
        menu.Opened += (s, e) =>
        {
            frente = Win.GetForegroundWindow();
            foreach (int b in new[] { 1, 2, 4, 0x1B }) Win.GetAsyncKeyState(b);
            t.Start();
        };
        menu.Closed += (s, e) => t.Stop();
        t.Tick += (s, e) =>
        {
            bool clique = false;
            foreach (int b in new[] { 1, 2, 4 }) clique |= Win.GetAsyncKeyState(b) != 0;
            Win.PT p;
            bool fora = clique && Win.GetCursorPos(out p) && !Win.Nossa(Win.WindowFromPoint(p));
            IntPtr agora = Win.GetForegroundWindow();
            bool trocou = agora != frente && agora != IntPtr.Zero && !Win.Nossa(agora);
            if (fora || trocou || Win.GetAsyncKeyState(0x1B) != 0) menu.IsOpen = false;
        };
    }
}

class Editor : Window
{
    readonly Relogio app;
    readonly ListBox lista = new ListBox();
    readonly StackPanel ajustes = new StackPanel { Margin = new Thickness(22, 4, 20, 20) };
    readonly List<Action> ler = new List<Action>();   // atualiza cada campo a partir da linha
    Button desfazer;
    CheckBox junto;
    bool mudo;

    // O que cada opção pronta coloca no texto.
    static readonly string[][] Prontos =
    {
        new[] { "Hora (15:19)", "{HH:mm}" },
        new[] { "Hora com segundos (15:19:42)", "{HH:mm:ss}" },
        new[] { "Só as horas (15)", "{HH}" },
        new[] { "Só os minutos (19)", "{mm}" },
        new[] { "Só os segundos (42)", "{ss}" },
        new[] { "Dia da semana (sábado)", "{dddd}" },
        new[] { "Dia da semana curto (sáb)", "{ddd}" },
        new[] { "Data (19 de dezembro, 2026)", "{d 'de' MMMM, yyyy}" },
        new[] { "Data sem o ano (19 de dezembro)", "{d 'de' MMMM}" },
        new[] { "Data em números (19/12/2026)", "{dd/MM/yyyy}" },
        new[] { "Só o dia (19)", "{dd}" },
        new[] { "Só o mês (dezembro)", "{MMMM}" },
        new[] { "Só o ano (2026)", "{yyyy}" },
        new[] { "Temperatura (28°)", "{temp}" },
        new[] { "Como está o tempo (Nublado)", "{clima}" },
        new[] { "Sensação térmica", "Sensação {sensacao}" },
        new[] { "Máxima e mínima de hoje", "{max} / {min}" },
        new[] { "Chance de chuva hoje", "Chuva {chuva}" },
        new[] { "Cidade", "{cidade}" },
        new[] { "Saudação (Boa tarde)", "{saudacao}" },
    };

    static readonly string[] Cores = { "#FFFFFF", "#F4F1E6", "#FCEE0A", "#FFC97A", "#FF8A3D", "#FF003C", "#FF4FD8", "#B58CFF", "#5EF6FF", "#00FFFF", "#3DDC97", "#0B0F14" };

    public Editor(Relogio app)
    {
        this.app = app;
        Title = "Neonite";
        Width = 800; Height = 720; MinWidth = 700; MinHeight = 420;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Background = Tema.P("#FF1E1E20");
        Foreground = Tema.P("#FFF2F2F2");
        FontFamily = new FontFamily("Segoe UI Variable Text, Segoe UI"); FontSize = 13;
        UseLayoutRounding = true;
        SourceInitialized += (s, e) => { int v = 1; Win.DwmSetWindowAttribute(new WindowInteropHelper(this).Handle, 20, ref v, 4); };

        var raiz = new DockPanel();
        var esquerda = new DockPanel { Width = 268 };
        DockPanel.SetDock(esquerda, Dock.Left);
        raiz.Children.Add(new Border { Child = esquerda, Background = Tema.P("#FF252527"), Padding = new Thickness(12, 12, 12, 12) });
        DockPanel.SetDock(raiz.Children[0], Dock.Left);

        var topo = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
        DockPanel.SetDock(topo, Dock.Top);
        var mais = Botao("Adicionar linha", null);
        mais.Click += (s, e) => MenuAdicionar(mais);
        DockPanel.SetDock(mais, Dock.Right);
        topo.Children.Add(mais);
        topo.Children.Add(new TextBlock { Text = "Linhas", FontSize = 16, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 0, 0) });
        esquerda.Children.Add(topo);

        var geral = Geral();
        DockPanel.SetDock(geral, Dock.Bottom);
        esquerda.Children.Add(geral);
        esquerda.Children.Add(lista);
        lista.SelectionChanged += (s, e) =>
        {
            var i = lista.SelectedItem as ListBoxItem;
            if (!mudo && i != null) app.Escolher((Linha)i.Tag);
        };
        lista.KeyDown += (s, e) => { if (e.Key == Key.Delete && app.Escolhida != null) app.Excluir(app.Escolhida); };

        raiz.Children.Add(new ScrollViewer { Content = ajustes, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Focusable = false });
        Content = raiz;
        PreviewKeyDown += Teclas;
        Recarregar();
    }

    void Teclas(object o, KeyEventArgs e)
    {
        if (Keyboard.FocusedElement is TextBox) return;
        if (e.Key == Key.Z && Keyboard.Modifiers == ModifierKeys.Control) { app.Desfazer(); e.Handled = true; }
    }

    // --- coluna da esquerda --------------------------------------------

    FrameworkElement Geral()
    {
        var p = new StackPanel { Margin = new Thickness(4, 10, 0, 0) };
        var estilo = Botao("Estilo pronto…", null);
        estilo.Click += (s, e) =>
        {
            var m = new ContextMenu { PlacementTarget = estilo, Placement = PlacementMode.Top };
            foreach (string n in Estilos.Nomes) { string nome = n; Tema.Item(m, nome, () => app.AplicarEstilo(nome)); }
            m.IsOpen = true;
        };
        desfazer = Botao("Desfazer", app.Desfazer);
        p.Children.Add(Lado(estilo, desfazer));
        p.Children.Add(Lado(Botao("Diminuir tudo", () => app.EscalarTudo(1 / 1.05)), Botao("Aumentar tudo", () => app.EscalarTudo(1.05))));

        junto = new CheckBox { Content = "Mover tudo junto", Margin = new Thickness(0, 10, 0, 0) };
        junto.Click += (s, e) => { app.D.MoverJunto = junto.IsChecked == true; app.Mudou(null); };
        p.Children.Add(junto);
        var inicio = new CheckBox { Content = "Iniciar com o Windows", Margin = new Thickness(0, 10, 0, 0), IsChecked = app.IniciaComWindows };
        inicio.Click += (s, e) => app.IniciaComWindows = inicio.IsChecked == true;
        p.Children.Add(inicio);

        p.Children.Add(Rotulo("Cidade do clima", 14));
        var cidade = new TextBox { Text = app.D.Cidade };
        AutomationProperties.SetName(cidade, "Cidade do clima");
        var aviso = new TextBlock { Foreground = Tema.P("#FFB0B0B6"), FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 0), Visibility = Visibility.Collapsed };
        var ok = Botao("Trocar", null);
        ok.Margin = new Thickness(6, 0, 0, 0);
        Action trocar = async () =>
        {
            if (cidade.Text.Trim() == "") return;
            ok.IsEnabled = false;
            aviso.Visibility = Visibility.Visible; aviso.Text = "Procurando…";
            try
            {
                string achou = await app.TrocarCidade(cidade.Text.Trim());
                aviso.Text = achou == null ? "Não achei essa cidade. Confira o nome." : "Clima de " + achou + ".";
                if (achou != null) cidade.Text = app.D.Cidade;
            }
            catch (Exception) { aviso.Text = "Não consegui procurar. Veja se a internet está funcionando."; }
            ok.IsEnabled = true;
        };
        ok.Click += (s, e) => trocar();
        cidade.KeyDown += (s, e) => { if (e.Key == Key.Enter) trocar(); };
        var linha = new DockPanel();
        DockPanel.SetDock(ok, Dock.Right);
        linha.Children.Add(ok); linha.Children.Add(cidade);
        p.Children.Add(linha);
        p.Children.Add(aviso);
        return p;
    }

    void MenuAdicionar(Button b)
    {
        var m = new ContextMenu { PlacementTarget = b, Placement = PlacementMode.Bottom };
        foreach (var x in Prontos)
        {
            string texto = x[1];
            if (texto == "{mm}" || texto == "{ss}" || texto == "{HH}" || texto == "{MMMM}" || texto == "{yyyy}" || texto == "{dd}") continue;
            Tema.Item(m, x[0], () => Nova(new Linha { Texto = texto }));
        }
        m.Items.Add(new Separator());
        Tema.Item(m, "Texto livre", () => Nova(new Linha { Texto = "Seu texto" }));
        Tema.Item(m, "Ícone do clima", () => Nova(new Linha { Tipo = "icone" }));
        Tema.Item(m, "Traço", () => Nova(new Linha { Tipo = "traco", Largura = 300 }));
        m.IsOpen = true;
    }

    // Nasce logo abaixo da última linha, com a mesma fonte e cor da escolhida.
    void Nova(Linha l)
    {
        var m = app.Escolhida != null && app.Escolhida.Tipo == "texto" ? app.Escolhida : app.D.Linhas.FirstOrDefault(x => x.Tipo == "texto");
        if (m != null) { l.Fonte = m.Fonte; l.Peso = m.Peso; l.Cor = m.Cor; }
        var telas = app.Janelas.Select(j => j.Tela).Where(r => !r.IsEmpty).ToList();
        var t = WF.Screen.PrimaryScreen.WorkingArea;
        l.X = telas.Count > 0 ? telas.Min(r => r.Left) : t.Width / 2 - 100;
        l.Y = telas.Count > 0 ? telas.Max(r => r.Bottom) + 22 : t.Height / 2;
        if (l.Y > t.Bottom - 60) l.Y = t.Height / 2;
        app.Adicionar(l, app.D.Linhas.Count);
    }

    string Nome(Linha l)
    {
        if (l.Tipo == "icone") return "Ícone do clima";
        if (l.Tipo == "traco") return "Traço";
        string s = Arte.Resolver(l, app.Clima, DateTime.Now, app.D.Cidade).Trim();
        return s == "" ? "(vazio)" : s;
    }

    public void Recarregar()
    {
        mudo = true;
        lista.Items.Clear();
        foreach (var l in app.D.Linhas)
        {
            var linha = l;
            var olho = new Button { Padding = new Thickness(6, 4, 6, 4), Background = Brushes.Transparent, BorderThickness = new Thickness(0), ToolTip = "Mostrar ou esconder" };
            olho.Template = (ControlTemplate)XamlReader.Parse("<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'><Border Background='Transparent' Padding='6,4'><ContentPresenter/></Border></ControlTemplate>");
            AutomationProperties.SetName(olho, "Mostrar ou esconder");
            var desenho = new TextBlock { FontFamily = Tema.Icones, FontSize = 15 };
            olho.Content = desenho;
            var nome = new TextBlock { TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(6, 0, 0, 1) };
            var p = new DockPanel();
            p.Children.Add(olho); p.Children.Add(nome);
            var item = new ListBoxItem { Content = p, Tag = linha, IsSelected = linha == app.Escolhida };
            Action pintar = () =>
            {
                desenho.Text = linha.Visivel ? "\uE7B3" : "\uED1A";
                nome.Text = Nome(linha);
                p.Opacity = linha.Visivel ? 1 : 0.5;
            };
            pintar();
            item.Resources["pintar"] = pintar;
            olho.Click += (s, e) => { linha.Visivel = !linha.Visivel; app.Mudou(linha); };
            lista.Items.Add(item);
        }
        if (lista.SelectedItem != null) lista.ScrollIntoView(lista.SelectedItem);
        mudo = false;
        MontarAjustes();
        Sincronizar();
    }

    // Traz para os campos o que mudou por fora (arrastar, rodinha do mouse...).
    public void Sincronizar()
    {
        if (mudo) return;
        mudo = true;
        foreach (ListBoxItem i in lista.Items) ((Action)i.Resources["pintar"])();
        foreach (var a in ler) a();
        desfazer.IsEnabled = app.PodeVoltar;
        junto.IsChecked = app.D.MoverJunto;
        mudo = false;
    }

    // --- ajustes da linha ----------------------------------------------

    void MontarAjustes()
    {
        ajustes.Children.Clear(); ler.Clear();
        var l = app.Escolhida;
        if (l == null)
        {
            ajustes.Children.Add(new TextBlock { Text = "Nenhuma linha ainda. Clique em \"Adicionar linha\" ou escolha um estilo pronto.", Margin = new Thickness(0, 16, 0, 0), TextWrapping = TextWrapping.Wrap });
            return;
        }
        ajustes.Children.Add(new TextBlock
        {
            Text = "Arraste as linhas direto na área de trabalho. O quadradinho no canto e a rodinha do mouse mudam o tamanho.",
            Foreground = Tema.P("#FFB0B0B6"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 10, 0, 0)
        });

        if (l.Tipo == "texto") CamposTexto(l);
        if (l.Tipo == "traco")
        {
            Regua("Comprimento", 1, 1200, 0, () => l.Largura, v => l.Largura = Math.Max(1, v));
            Regua("Espessura", 1, 300, 0, () => l.Espessura, v => l.Espessura = Math.Max(1, v));
        }
        else Regua("Tamanho", 8, 400, 0, () => l.Tamanho, v => l.Tamanho = Math.Max(8, Math.Min(800, v)));
        if (l.Tipo == "texto")
        {
            Regua("Espaço entre as letras", -10, 100, 0, () => l.Espaco, v => l.Espaco = v);
            Regua("Esticar até a largura (0 = não esticar)", 0, 1000, 0, () => l.Largura, v => l.Largura = Math.Max(0, v));
        }
        CampoCor(l);
        Regua("Opacidade", 0, 100, 0, () => l.Opacidade, v => l.Opacidade = v);
        Regua("Brilho neon", 0, 100, 0, () => l.Brilho, v => l.Brilho = v);
        Regua("Sombra", 0, 100, 0, () => l.Sombra, v => l.Sombra = v);
        Regua("Efeito glitch", 0, 12, 1, () => l.Glitch, v => l.Glitch = Math.Max(0, Math.Min(40, v)));

        var lados = new[] { "esquerda", "centro", "direita" };
        Escolha("Alinhamento", new[] { "Esquerda", "Centro", "Direita" }, () => Array.IndexOf(lados, l.Alinhamento), i => Alinhar(l, lados[i]));

        ajustes.Children.Add(Rotulo("Posição na tela", 14));
        ajustes.Children.Add(Lado(Numero("X", () => l.X, v => l.X = v, 0, 90), Numero("Y", () => l.Y, v => l.Y = v, 0, 90)));

        var copia = Botao("Duplicar linha", () =>
        {
            var d = new Dados { Linhas = { l } };
            var n = Dados.Ler(d.Escrever()).Linhas[0];
            n.X += 24; n.Y += 24;
            app.Adicionar(n, app.D.Linhas.IndexOf(l) + 1);
        });
        var tira = Botao("Excluir linha", () => app.Excluir(l));
        var fim = Lado(copia, tira);
        fim.Margin = new Thickness(0, 22, 0, 0);
        ajustes.Children.Add(fim);
    }

    // Troca o ponto de apoio sem tirar a linha do lugar.
    void Alinhar(Linha l, string lado)
    {
        var j = app.Janelas.FirstOrDefault(x => x.L == l);
        var t = j == null ? Rect.Empty : j.Tela;
        l.Alinhamento = lado;
        if (!t.IsEmpty) l.X = lado == "centro" ? t.Left + t.Width / 2 : lado == "direita" ? t.Right : t.Left;
    }

    void CamposTexto(Linha l)
    {
        var nomes = Prontos.Select(x => x[0]).Concat(new[] { "Texto livre" }).ToArray();
        Func<int> qual = () => { int i = Array.FindIndex(Prontos, x => x[1] == l.Texto); return i < 0 ? Prontos.Length : i; };
        Escolha("O que mostrar", nomes, qual, i => { if (i < Prontos.Length) l.Texto = Prontos[i][1]; else if (qual() < Prontos.Length) l.Texto = "Seu texto"; });

        ajustes.Children.Add(Rotulo("Texto", 14));
        var t = new TextBox { Text = l.Texto };
        AutomationProperties.SetName(t, "Texto");
        t.TextChanged += (s, e) => { if (mudo) return; l.Texto = t.Text; app.Mudou(l); };
        ler.Add(() => { if (t.Text != l.Texto) t.Text = l.Texto; });
        ajustes.Children.Add(t);
        ajustes.Children.Add(new TextBlock
        {
            Text = "Dá para misturar. Exemplo: Hoje faz {temp} em {cidade}. O que fica entre chaves é trocado sozinho.",
            Foreground = Tema.P("#FFB0B0B6"), FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 0)
        });
        var m = new CheckBox { Content = "Tudo em maiúsculas", Margin = new Thickness(0, 10, 0, 0) };
        m.Click += (s, e) => { l.Maiusculas = m.IsChecked == true; app.Mudou(l); };
        ler.Add(() => m.IsChecked = l.Maiusculas);
        ajustes.Children.Add(m);

        ajustes.Children.Add(Rotulo("Fonte", 14));
        var f = new ComboBox(); var peso = new ComboBox { Margin = new Thickness(8, 0, 0, 0) };
        AutomationProperties.SetName(f, "Fonte"); AutomationProperties.SetName(peso, "Grossura");
        Action encher = () =>
        {
            f.Items.Add(new ComboBoxItem { Content = "Fontes do relógio", IsEnabled = false, FontSize = 12 });
            foreach (var n in Letras.DaPasta.Keys.Where(x => x != "Weather Icons")) f.Items.Add(new ComboBoxItem { Content = n, Tag = n, FontFamily = Letras.Achar(n), FontSize = 16 });
            f.Items.Add(new ComboBoxItem { Content = "Fontes do Windows", IsEnabled = false, FontSize = 12 });
            foreach (var n in Letras.DoWindows()) f.Items.Add(new ComboBoxItem { Content = n, Tag = n, FontFamily = Letras.Achar(n), FontSize = 15 });
        };
        encher();
        f.SelectionChanged += (s, e) =>
        {
            var i = f.SelectedItem as ComboBoxItem;
            if (mudo || i == null || i.Tag == null) return;
            l.Fonte = (string)i.Tag;
            app.Mudou(l);
        };
        string pesosDe = null;
        peso.SelectionChanged += (s, e) =>
        {
            var i = peso.SelectedItem as ComboBoxItem;
            if (mudo || i == null) return;
            l.Peso = (int)i.Tag; app.Mudou(l);
        };
        ler.Add(() =>
        {
            f.SelectedItem = f.Items.Cast<ComboBoxItem>().FirstOrDefault(i => string.Equals((string)i.Tag, l.Fonte, StringComparison.OrdinalIgnoreCase));
            if (pesosDe != l.Fonte)
            {
                pesosDe = l.Fonte;
                peso.Items.Clear();
                foreach (int p in Letras.Pesos(l.Fonte)) peso.Items.Add(new ComboBoxItem { Content = NomePeso(p), Tag = p });
            }
            peso.SelectedItem = peso.Items.Cast<ComboBoxItem>().OrderBy(i => Math.Abs((int)i.Tag - l.Peso)).FirstOrDefault();
        });
        var g = new Grid();
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.6, GridUnitType.Star) });
        g.ColumnDefinitions.Add(new ColumnDefinition());
        Grid.SetColumn(peso, 1);
        g.Children.Add(f); g.Children.Add(peso);
        ajustes.Children.Add(g);
    }

    static string NomePeso(int p)
    {
        return p <= 150 ? "Bem fina" : p <= 250 ? "Extra leve" : p <= 350 ? "Leve" : p <= 450 ? "Normal" : p <= 550 ? "Média" : p <= 650 ? "Seminegrito" : p <= 750 ? "Negrito" : p <= 850 ? "Extra negrito" : "Preta";
    }

    void CampoCor(Linha l)
    {
        ajustes.Children.Add(Rotulo("Cor", 14));
        var amostras = new WrapPanel();
        foreach (string c in Cores)
        {
            string cor = c;
            var b = new Button { Width = 26, Height = 26, Padding = new Thickness(0), Margin = new Thickness(0, 0, 7, 7), Background = Tema.P(cor), ToolTip = cor };
            AutomationProperties.SetName(b, "Cor " + cor);
            b.Click += (s, e) => { l.Cor = cor; app.Mudou(l); };
            amostras.Children.Add(b);
        }
        ajustes.Children.Add(amostras);
        var caixa = new TextBox { Width = 100 };
        AutomationProperties.SetName(caixa, "Código da cor");
        var quadro = new Border { Width = 30, CornerRadius = new CornerRadius(4), BorderThickness = new Thickness(1), BorderBrush = Tema.P("#FF8A8A90"), Margin = new Thickness(0, 0, 8, 0) };
        var outra = Botao("Outra cor…", () =>
        {
            var a = Arte.Cor(l.Cor);
            using (var d = new WF.ColorDialog { FullOpen = true, Color = System.Drawing.Color.FromArgb(a.R, a.G, a.B) })
                if (d.ShowDialog(new Dono(this)) == WF.DialogResult.OK) { l.Cor = "#" + d.Color.R.ToString("X2") + d.Color.G.ToString("X2") + d.Color.B.ToString("X2"); app.Mudou(l); }
        });
        outra.Margin = new Thickness(8, 0, 0, 0);
        caixa.TextChanged += (s, e) =>
        {
            if (mudo) return;
            string h = caixa.Text.Trim().TrimStart('#'); int n;
            if (h.Length != 6 || !int.TryParse(h, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out n)) return;
            l.Cor = "#" + h.ToUpperInvariant(); app.Mudou(l);
        };
        ler.Add(() =>
        {
            quadro.Background = new SolidColorBrush(Arte.Cor(l.Cor));
            if (!caixa.IsKeyboardFocused) caixa.Text = l.Cor;
        });
        var p = new StackPanel { Orientation = Orientation.Horizontal };
        p.Children.Add(quadro); p.Children.Add(caixa); p.Children.Add(outra);
        ajustes.Children.Add(p);
    }

    class Dono : WF.IWin32Window
    {
        readonly IntPtr h;
        public Dono(Window w) { h = new WindowInteropHelper(w).Handle; }
        public IntPtr Handle { get { return h; } }
    }

    // --- peças ------------------------------------------------------------

    static TextBlock Rotulo(string s, double acima)
    {
        return new TextBlock { Text = s, Margin = new Thickness(0, acima, 0, 5), Foreground = Tema.P("#FFD6D6DA") };
    }

    static Button Botao(string s, Action acao)
    {
        var b = new Button { Content = s };
        if (acao != null) b.Click += (o, e) => acao();
        return b;
    }

    static Grid Lado(FrameworkElement a, FrameworkElement b)
    {
        var g = new Grid { Margin = new Thickness(0, 8, 0, 0) };
        g.ColumnDefinitions.Add(new ColumnDefinition());
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
        g.ColumnDefinitions.Add(new ColumnDefinition());
        Grid.SetColumn(b, 2);
        g.Children.Add(a); g.Children.Add(b);
        return g;
    }

    void Escolha(string nome, string[] opcoes, Func<int> pega, Action<int> poe)
    {
        ajustes.Children.Add(Rotulo(nome, 14));
        var c = new ComboBox();
        AutomationProperties.SetName(c, nome);
        foreach (var o in opcoes) c.Items.Add(new ComboBoxItem { Content = o });
        var l = app.Escolhida;
        c.SelectionChanged += (s, e) => { if (mudo || c.SelectedIndex < 0) return; poe(c.SelectedIndex); app.Mudou(l); };
        ler.Add(() => c.SelectedIndex = pega());
        ajustes.Children.Add(c);
    }

    // Caixinha de número: aceita digitar, setas do teclado e vírgula ou ponto.
    FrameworkElement Numero(string nome, Func<double> pega, Action<double> poe, int casas, double largura)
    {
        var l = app.Escolhida;
        var t = new TextBox { MinWidth = 60 };
        AutomationProperties.SetName(t, nome);
        Action<double> usar = v => { poe(v); app.Mudou(l); };
        t.TextChanged += (s, e) =>
        {
            double v;
            if (!mudo && double.TryParse(t.Text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v) && Math.Abs(v) < 100000) usar(v);
        };
        t.PreviewKeyDown += (s, e) =>
        {
            int d = e.Key == Key.Up ? 1 : e.Key == Key.Down ? -1 : 0;
            if (d == 0) return;
            usar(pega() + d * (Keyboard.Modifiers == ModifierKeys.Shift ? 10 : casas > 0 ? 0.5 : 1));
            mudo = true; t.Text = Escrito(pega(), casas); t.CaretIndex = t.Text.Length; mudo = false;
            e.Handled = true;
        };
        Action mostrar = () => t.Text = Escrito(pega(), casas);
        t.LostKeyboardFocus += (s, e) => { mudo = true; mostrar(); mudo = false; };
        ler.Add(() => { if (!t.IsKeyboardFocused) mostrar(); });
        if (nome.Length > 1) { t.Width = largura; return t; }
        var p = new DockPanel();
        p.Children.Add(new TextBlock { Text = nome, Width = 18, VerticalAlignment = VerticalAlignment.Center, Foreground = Tema.P("#FFB0B0B6") });
        p.Children.Add(t);
        return p;
    }

    static string Escrito(double v, int casas) { return Math.Round(v, casas).ToString(new CultureInfo("pt-BR")); }

    void Regua(string nome, double min, double max, int casas, Func<double> pega, Action<double> poe)
    {
        ajustes.Children.Add(Rotulo(nome, 14));
        var l = app.Escolhida;
        var s = new Slider { Minimum = min, Maximum = max, SmallChange = casas > 0 ? 0.5 : 1, LargeChange = casas > 0 ? 1 : 5 };
        AutomationProperties.SetName(s, nome);
        s.ValueChanged += (o, e) => { if (mudo) return; poe(Math.Round(s.Value, casas)); app.Mudou(l); };
        ler.Add(() => s.Value = Math.Max(min, Math.Min(max, pega())));
        var n = Numero(nome, pega, poe, casas, 64);
        n.Margin = new Thickness(10, 0, 0, 0);
        DockPanel.SetDock(n, Dock.Right);
        var p = new DockPanel();
        p.Children.Add(n); p.Children.Add(s);
        ajustes.Children.Add(p);
    }
}
