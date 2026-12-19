// O que o relógio mostra (linhas e clima) e como cada linha é desenhada.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;

// Uma linha do relógio. X é o ponto de apoio (esquerda, centro ou direita, conforme o alinhamento) e Y é o topo das letras.
public class Linha
{
    public string Tipo = "texto";      // texto, icone (clima) ou traco
    public string Texto = "{HH:mm}";
    public string Fonte = "Rajdhani";
    public int Peso = 500;
    public double Tamanho = 40;
    public double Espaco;              // espaço entre letras, em % do tamanho
    public double Largura;             // texto: espalha as letras até essa largura (0 = normal); traço: comprimento
    public double Espessura = 2;       // só do traço
    public string Cor = "#FFFFFF";
    public double Opacidade = 100;
    public double Brilho;
    public double Sombra = 50;
    public double Glitch;
    public string Alinhamento = "esquerda";
    public bool Maiusculas;
    public bool Visivel = true;
    public double X = 100, Y = 100;
}

public class Dados
{
    public List<Linha> Linhas = new List<Linha>();
    public string Cidade = "";
    public double Latitude, Longitude;
    public bool Travado = true;
    public bool MoverJunto;

    public static Dados Ler(string json)
    {
        var d = new JavaScriptSerializer().Deserialize<Dados>(json);
        if (d == null || d.Linhas == null) throw new InvalidDataException();
        d.Linhas.RemoveAll(l => l == null);
        return d;
    }

    public string Escrever()
    {
        // Um item por linha, para dar para abrir no Bloco de Notas.
        return new JavaScriptSerializer().Serialize(this).Replace("{\"Tipo\"", "\r\n  {\"Tipo\"").Replace("}],\"", "}\r\n],\"");
    }
}

public class Clima
{
    public double Agora, Sensacao, Max, Min;
    public int Codigo, Chuva;
    public bool Dia = true;
    public DateTime Hora;

    public static Clima Ler(string json, DateTime hora)
    {
        var inv = CultureInfo.InvariantCulture;
        var d = (Dictionary<string, object>)new JavaScriptSerializer().DeserializeObject(json);
        var a = (Dictionary<string, object>)d["current"];
        var dia = (Dictionary<string, object>)d["daily"];
        Func<string, double> hoje = k => Convert.ToDouble(((object[])dia[k])[0] ?? 0, inv);
        return new Clima
        {
            Agora = Convert.ToDouble(a["temperature_2m"], inv),
            Sensacao = Convert.ToDouble(a["apparent_temperature"], inv),
            Codigo = Convert.ToInt32(a["weather_code"]),
            Dia = Convert.ToInt32(a["is_day"]) == 1,
            Max = hoje("temperature_2m_max"), Min = hoje("temperature_2m_min"),
            Chuva = (int)hoje("precipitation_probability_max"),
            Hora = hora
        };
    }

    public string Descricao() { return Lang.T(Nome()); }

    string Nome()
    {
        int c = Codigo;
        switch (c)
        {
            case 0: return "Céu limpo";
            case 1: return "Quase limpo";
            case 2: return "Parcialmente nublado";
            case 3: return "Nublado";
            case 45: case 48: return "Neblina";
            case 61: return "Chuva fraca";
            case 63: return "Chuva";
            case 65: return "Chuva forte";
            case 66: case 67: return "Chuva gelada";
            case 80: return "Pancadas fracas";
            case 81: return "Pancadas de chuva";
            case 82: return "Pancadas fortes";
            case 95: return "Trovoadas";
            case 96: case 99: return "Trovoadas com granizo";
        }
        return c >= 51 && c <= 57 ? "Garoa" : c >= 71 ? "Neve" : "";
    }

    // Letra do ícone na fonte Weather Icons.
    public string Icone()
    {
        int c = Codigo;
        if (c == 0) return Dia ? "\uf00d" : "\uf02e";
        if (c <= 2) return Dia ? "\uf002" : "\uf086";
        if (c == 3) return "\uf013";
        if (c == 45 || c == 48) return "\uf014";
        if (c <= 57) return "\uf01c";
        if (c == 66 || c == 67) return "\uf0b5";
        if (c <= 65) return "\uf019";
        if (c <= 77 || c == 85 || c == 86) return "\uf01b";
        if (c <= 82) return "\uf01a";
        return "\uf01e";
    }
}

static class Letras
{
    public static readonly SortedDictionary<string, FontFamily> DaPasta = new SortedDictionary<string, FontFamily>(StringComparer.OrdinalIgnoreCase);
    static List<string> doWindows;

    public static void Carregar(string pasta)
    {
        DaPasta.Clear();
        if (!Directory.Exists(pasta)) return;
        foreach (var f in Fonts.GetFontFamilies(pasta.TrimEnd('\\') + "\\")) DaPasta[Nome(f)] = f;
    }

    public static string Nome(FontFamily f)
    {
        string n;
        var en = System.Windows.Markup.XmlLanguage.GetLanguage("en-us");
        return f.FamilyNames.TryGetValue(en, out n) ? n : f.FamilyNames.Values.FirstOrDefault() ?? f.Source;
    }

    public static List<string> DoWindows()
    {
        return doWindows ?? (doWindows = Fonts.SystemFontFamilies.Select(Nome).Where(n => !DaPasta.ContainsKey(n)).Distinct().OrderBy(n => n).ToList());
    }

    public static FontFamily Achar(string nome)
    {
        FontFamily f;
        return DaPasta.TryGetValue(nome ?? "", out f) ? f : new FontFamily(string.IsNullOrEmpty(nome) ? "Segoe UI" : nome);
    }

    public static List<int> Pesos(string nome)
    {
        return Achar(nome).FamilyTypefaces.Select(t => t.Weight.ToOpenTypeWeight()).Distinct().OrderBy(p => p).ToList();
    }

    public static Typeface Tipo(string nome, int peso)
    {
        var f = Achar(nome);
        // Algumas famílias só existem estreitas: usa a largura que ela tem.
        var t = f.FamilyTypefaces.OrderBy(x => Math.Abs(x.Weight.ToOpenTypeWeight() - peso)).ThenBy(x => x.Style == FontStyles.Normal ? 0 : 1)
            .ThenBy(x => Math.Abs(x.Stretch.ToOpenTypeStretch() - 5)).FirstOrDefault();
        return t == null ? new Typeface(f, FontStyles.Normal, FontWeight.FromOpenTypeWeight(Math.Max(1, Math.Min(999, peso))), FontStretches.Normal)
            : new Typeface(f, t.Style, t.Weight, t.Stretch);
    }
}

// Linha pronta para pintar. Área é em relação ao ponto de apoio da linha.
class Pintura
{
    public Visual Imagem;
    public Rect Area, Tinta;
}

static class Arte
{
    static CultureInfo Cultura { get { return Lang.Culture; } }

    public static bool Vale(Clima c, DateTime agora) { return c != null && Math.Abs((agora - c.Hora).TotalHours) < 6; }

    // Troca {HH:mm}, {dddd}, {temp}... pelo valor do momento.
    public static string Resolver(Linha l, Clima c, DateTime agora, string cidade)
    {
        bool tem = Vale(c, agora);
        if (l.Tipo == "icone") return tem ? c.Icone() : "";
        if (l.Tipo == "traco") return "";
        string s = Regex.Replace(l.Texto ?? "", @"\{([^{}]+)\}", m =>
        {
            string k = m.Groups[1].Value;
            switch (k.Trim().ToLowerInvariant())
            {
                case "temp": return tem ? Grau(c.Agora) : "--°";
                case "sensacao": return tem ? Grau(c.Sensacao) : "--°";
                case "max": return tem ? Grau(c.Max) : "--°";
                case "min": return tem ? Grau(c.Min) : "--°";
                case "chuva": return tem ? c.Chuva + "%" : "--%";
                case "clima": return tem ? c.Descricao() : "";
                case "cidade": return cidade ?? "";
                case "saudacao": return Lang.T(agora.Hour < 5 ? "Boa madrugada" : agora.Hour < 12 ? "Bom dia" : agora.Hour < 18 ? "Boa tarde" : "Boa noite");
            }
            // Datas por extenso das opções prontas: a ordem muda com o idioma.
            if (k == Lang.DatePt) k = Lang.Date; else if (k == Lang.DayPt) k = Lang.Day;
            try { return agora.ToString(k.Length == 1 ? "%" + k : k, Cultura); } catch (FormatException) { return m.Value; }
        });
        return l.Maiusculas ? s.ToUpper(Cultura) : s;
    }

    static string Grau(double v) { return Math.Round(v).ToString("0", Cultura).Replace("-0", "0") + "°"; }

    public static Color Cor(string hex)
    {
        try { return (Color)ColorConverter.ConvertFromString(hex); } catch { return Colors.White; }
    }

    static Geometry Contorno(Linha l, string texto)
    {
        double tam = Math.Max(4, Math.Min(900, l.Tamanho));
        if (l.Tipo == "traco") return new RectangleGeometry(new Rect(0, 0, Math.Max(1, l.Largura), Math.Max(1, l.Espessura)));
        var g = new GeometryGroup { FillRule = FillRule.Nonzero };
        if (texto.Trim() == "") return g;
        if (l.Tipo == "icone")
        {
            var ic = Forma(texto, Letras.Tipo("Weather Icons", 400), tam);
            var b = ic.Geometry.Bounds;
            ic.Geometry.Transform = new TranslateTransform(-b.Left, tam / 2 - (b.Top + b.Height / 2));
            g.Children.Add(ic.Geometry);
            return g;
        }
        var tipo = Letras.Tipo(l.Fonte, l.Peso);
        GlyphTypeface gt;
        double topo = tipo.TryGetGlyphTypeface(out gt) && gt.CapsHeight > 0 ? (gt.Baseline - gt.CapsHeight) * tam : 0;
        var letras = new List<Glifo>();
        var e = StringInfo.GetTextElementEnumerator(texto);
        while (e.MoveNext()) letras.Add(Forma(e.GetTextElement(), tipo, tam));
        // Com segundos na tela, todo número ocupa o mesmo espaço para o texto não ficar tremendo.
        if (l.Texto.Contains("ss"))
        {
            double w = Enumerable.Range(0, 10).Max(i => Forma(i.ToString(), tipo, tam).Avanco);
            foreach (var x in letras) if (x.Numero) { x.Recuo = (w - x.Avanco) / 2; x.Avanco = w; }
        }
        double esp = l.Espaco / 100 * tam;
        if (l.Largura > 0 && letras.Count > 1)
        {
            var p = letras[0]; var u = letras[letras.Count - 1];
            double natural = letras.Sum(x => x.Avanco) - Borda(p, true) - Borda(u, false);
            esp = (l.Largura - natural) / (letras.Count - 1);
        }
        double pos = 0;
        foreach (var x in letras)
        {
            if (!x.Geometry.IsEmpty()) { x.Geometry.Transform = new TranslateTransform(pos + x.Recuo, -topo); g.Children.Add(x.Geometry); }
            pos += x.Avanco + esp;
        }
        return g;
    }

    class Glifo { public Geometry Geometry; public double Avanco, Recuo; public bool Numero; }

    static double Borda(Glifo x, bool esquerda)
    {
        var b = x.Geometry.Bounds;
        return b.IsEmpty ? 0 : esquerda ? b.Left : x.Avanco - b.Right;
    }

    static Glifo Forma(string s, Typeface t, double tam)
    {
#pragma warning disable 618
        var f = new FormattedText(s, Cultura, FlowDirection.LeftToRight, t, tam, Brushes.White);
#pragma warning restore 618
        var b = f.BuildGeometry(new Point(0, 0));
        // O ponto de partida do FormattedText é a linha da fonte; aqui tudo passa a contar da linha de base da própria fonte.
        GlyphTypeface gt;
        double ajuste = t.TryGetGlyphTypeface(out gt) ? gt.Baseline * tam - f.Baseline : 0;
        var g = new GeometryGroup { FillRule = FillRule.Nonzero };
        if (b != null && !b.IsEmpty()) { var c = b.Clone(); c.Transform = new TranslateTransform(0, ajuste); g.Children.Add(c); }
        return new Glifo { Geometry = g, Avanco = f.WidthIncludingTrailingWhitespace, Numero = s.Length == 1 && char.IsDigit(s[0]) };
    }

    // moldura: 0 = nenhuma, 1 = destravado, 2 = linha escolhida no editor
    public static Pintura Pintar(Linha l, Clima c, DateTime agora, string cidade, int moldura)
    {
        string texto = Resolver(l, c, agora, cidade);
        if (texto == "" && l.Tipo != "traco" && moldura > 0) texto = l.Tipo == "icone" ? "\uf07b" : Lang.T("(vazio)");
        var g = Contorno(l, texto);
        var b = g.Bounds;
        if (b.IsEmpty) return null;
        double dx = l.Alinhamento == "centro" ? -(b.Left + b.Width / 2) : l.Alinhamento == "direita" ? -b.Right : -b.Left;
        var tudo = new GeometryGroup { FillRule = FillRule.Nonzero, Transform = new TranslateTransform(dx, 0) };
        tudo.Children.Add(g);
        tudo.Freeze();
        var tinta = tudo.Bounds;

        double altura = l.Tipo == "traco" ? 30 : Math.Max(12, l.Tamanho);
        double sombra = Math.Max(0, Math.Min(100, l.Sombra)) / 100, brilho = Math.Max(0, Math.Min(100, l.Brilho)) / 100;
        double raioS = Math.Min(40, 8 + altura * 0.16), raioB = Math.Min(70, 10 + altura * 0.35);
        double folga = Math.Ceiling(Math.Max(Math.Max(sombra > 0 ? raioS + 4 : 0, brilho > 0 ? raioB + 4 : 0), 12) + Math.Abs(l.Glitch));
        var area = tinta; area.Inflate(folga, folga);

        var cor = Cor(l.Cor);
        var raiz = new ContainerVisual { Opacity = Math.Max(0, Math.Min(100, l.Opacidade)) / 100 };
        if (sombra > 0)
        {
            // Duas camadas: uma larga, que escurece o fundo, e uma justa, que recorta a letra.
            raiz.Children.Add(Borrao(tudo, Color.FromRgb(3, 7, 14), raioS, sombra * 0.85, altura * 0.07));
            raiz.Children.Add(Borrao(tudo, Color.FromRgb(3, 7, 14), 5, sombra * 0.6, 1.5));
        }
        if (brilho > 0)
        {
            raiz.Children.Add(Borrao(tudo, cor, raioB, brilho * 0.75, altura * 0.03));
            raiz.Children.Add(Borrao(tudo, cor, raioB * 0.3, brilho * 0.6, 0));
        }
        if (l.Glitch > 0)
        {
            raiz.Children.Add(Deslocado(tudo, Color.FromRgb(255, 0, 60), -l.Glitch, l.Glitch * 0.25));
            raiz.Children.Add(Deslocado(tudo, Color.FromRgb(0, 229, 255), l.Glitch, -l.Glitch * 0.25));
        }
        raiz.Children.Add(Deslocado(tudo, cor, 0, 0));

        var fora = new ContainerVisual();
        var base_ = new DrawingVisual();
        using (var d = base_.RenderOpen())
        {
            // Quase invisível: deixa o mouse pegar a linha também entre as letras.
            var caixa = tinta; caixa.Inflate(8, 8);
            d.DrawRectangle(new SolidColorBrush(Color.FromArgb((byte)(moldura > 0 ? 40 : 1), 0, 0, 0)), null, caixa);
        }
        fora.Children.Add(base_);
        fora.Children.Add(raiz);
        if (moldura > 0)
        {
            var m = new DrawingVisual();
            using (var d = m.RenderOpen())
            {
                var caixa = tinta; caixa.Inflate(8, 8);
                var pincel = new SolidColorBrush(moldura == 2 ? Color.FromRgb(252, 238, 10) : Color.FromArgb(150, 255, 255, 255));
                d.DrawRectangle(null, new Pen(pincel, moldura == 2 ? 1.5 : 1) { DashStyle = moldura == 2 ? DashStyles.Solid : new DashStyle(new double[] { 4, 4 }, 0) }, caixa);
                d.DrawRectangle(pincel, null, new Rect(caixa.Right - 5, caixa.Bottom - 5, 10, 10));
            }
            fora.Children.Add(m);
        }
        return new Pintura { Imagem = fora, Area = area, Tinta = tinta };
    }

    static Visual Borrao(Geometry g, Color cor, double raio, double forca, double engordar)
    {
        var v = new DrawingVisual { Effect = new BlurEffect { Radius = raio, RenderingBias = RenderingBias.Quality }, Opacity = Math.Min(1, forca) };
        var p = new SolidColorBrush(cor);
        using (var d = v.RenderOpen())
            d.DrawGeometry(p, engordar > 0 ? new Pen(p, engordar) { LineJoin = PenLineJoin.Round } : null, g);
        return v;
    }

    static Visual Deslocado(Geometry g, Color cor, double x, double y)
    {
        var v = new DrawingVisual { Offset = new Vector(x, y) };
        using (var d = v.RenderOpen()) d.DrawGeometry(new SolidColorBrush(cor), null, g);
        return v;
    }
}

// Pontos de partida. Medidas para uma tela 1920x1080; em outras, tudo é ajustado pela altura.
static class Estilos
{
    const string Amarelo = "#FCEE0A", Ciano = "#5EF6FF", Claro = "#F4F1E6", Sol = "#FFC97A";
    const string Data = "{d 'de' MMMM, yyyy}";

    public static readonly string[] Nomes = { "Night City", "Letreiro", "Pôr do sol", "Pixel (o antigo)" };

    public static List<Linha> Criar(string nome, double alturaTela)
    {
        var r = nome == Nomes[1] ? Letreiro() : nome == Nomes[2] ? PorDoSol() : nome == Nomes[3] ? Pixel() : NightCity();
        double k = alturaTela / 1080;
        if (Math.Abs(k - 1) > 0.01)
            foreach (var l in r) { l.X *= k; l.Y *= k; l.Tamanho *= k; l.Largura *= k; l.Espessura *= k; }
        return r;
    }

    static List<Linha> NightCity()
    {
        return new List<Linha>
        {
            new Linha { Tipo = "icone", Tamanho = 34, X = 92, Y = 618, Cor = Ciano, Brilho = 25 },
            new Linha { Texto = "{temp}", Fonte = "Rajdhani", Peso = 600, Tamanho = 46, X = 146, Y = 620, Cor = Claro },
            new Linha { Texto = "{clima}", Fonte = "Rajdhani", Peso = 500, Tamanho = 23, X = 212, Y = 635, Cor = Claro, Opacidade = 90 },
            new Linha { Tipo = "traco", Largura = 5, Espessura = 132, X = 68, Y = 676, Cor = Amarelo, Brilho = 35 },
            new Linha { Texto = "{HH:mm}", Fonte = "Rajdhani", Peso = 600, Tamanho = 205, X = 92, Y = 676, Cor = Amarelo, Brilho = 18, Sombra = 60, Glitch = 2 },
            new Linha { Texto = "{dddd}", Fonte = "Rajdhani", Peso = 700, Tamanho = 34, Espaco = 24, X = 92, Y = 832, Cor = Ciano, Brilho = 25, Maiusculas = true },
            new Linha { Texto = Data, Fonte = "Rajdhani", Peso = 500, Tamanho = 24, Espaco = 8, X = 92, Y = 870, Cor = Claro, Maiusculas = true },
        };
    }

    static List<Linha> Letreiro()
    {
        return new List<Linha>
        {
            new Linha { Texto = "{HH}", Fonte = "Chakra Petch", Peso = 700, Tamanho = 170, X = 68, Y = 590, Cor = Claro, Sombra = 60 },
            new Linha { Texto = "{mm}", Fonte = "Chakra Petch", Peso = 300, Tamanho = 170, X = 68, Y = 728, Cor = Ciano, Brilho = 30, Sombra = 60 },
            new Linha { Tipo = "traco", Largura = 3, Espessura = 257, X = 300, Y = 590, Cor = Amarelo, Brilho = 30 },
            new Linha { Texto = "{dddd}", Fonte = "Chakra Petch", Peso = 600, Tamanho = 30, X = 322, Y = 590, Cor = Amarelo, Maiusculas = true, Espaco = 4 },
            new Linha { Texto = Data, Fonte = "Chakra Petch", Peso = 400, Tamanho = 20, X = 322, Y = 626, Cor = Claro },
            new Linha { Tipo = "icone", Tamanho = 40, X = 322, Y = 758, Cor = Ciano, Brilho = 25 },
            new Linha { Texto = "{temp}", Fonte = "Chakra Petch", Peso = 600, Tamanho = 42, X = 384, Y = 762, Cor = Claro },
            new Linha { Texto = "{clima}", Fonte = "Chakra Petch", Peso = 400, Tamanho = 20, X = 322, Y = 833, Cor = Claro },
        };
    }

    static List<Linha> PorDoSol()
    {
        return new List<Linha>
        {
            new Linha { Texto = "{dddd}", Fonte = "Saira", Peso = 600, Tamanho = 34, X = 68, Y = 640, Cor = Sol, Largura = 330, Maiusculas = true },
            new Linha { Texto = "{HH:mm}", Fonte = "Saira", Peso = 300, Tamanho = 230, X = 68, Y = 684, Cor = "#FFF6E5", Largura = 330, Sombra = 60 },
            new Linha { Tipo = "traco", Largura = 330, Espessura = 2, X = 68, Y = 868, Cor = Sol },
            new Linha { Texto = Data, Fonte = "Saira", Peso = 400, Tamanho = 25, Espaco = 6, X = 68, Y = 886, Cor = "#FFF6E5", Maiusculas = true },
            new Linha { Tipo = "icone", Tamanho = 22, X = 68, Y = 920, Cor = Sol },
            new Linha { Texto = "{temp}  {clima}", Fonte = "Saira", Peso = 400, Tamanho = 25, Espaco = 3, X = 106, Y = 922, Cor = "#FFF6E5" },
        };
    }

    static List<Linha> Pixel()
    {
        const string p = "Pixelify Sans", c = "#00FFFF";
        return new List<Linha>
        {
            new Linha { Tipo = "icone", Tamanho = 34, X = 68, Y = 602, Cor = c },
            new Linha { Texto = "{temp}", Fonte = p, Peso = 400, Tamanho = 40, X = 112, Y = 605, Cor = c },
            new Linha { Texto = "{clima}", Fonte = p, Peso = 400, Tamanho = 18, X = 180, Y = 613, Cor = c },
            new Linha { Texto = "{HH:mm}", Fonte = p, Peso = 400, Tamanho = 150, X = 68, Y = 656, Cor = c, Largura = 336 },
            new Linha { Texto = "{dddd}", Fonte = p, Peso = 400, Tamanho = 30, X = 68, Y = 778, Cor = c, Largura = 336, Maiusculas = true },
            new Linha { Texto = "{d 'de' MMMM, yyyy}.", Fonte = p, Peso = 400, Tamanho = 18, Espaco = 22, X = 236, Y = 812, Cor = c, Alinhamento = "centro", Maiusculas = true },
            new Linha { Tipo = "traco", Largura = 336, Espessura = 1.5, X = 68, Y = 842, Cor = c, Opacidade = 75 },
        };
    }
}
