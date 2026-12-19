// Opções ligadas e desligadas nos menus, guardadas ao lado do programa. Só o que sai do padrão vai para o arquivo.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

static class Prefs
{
    public const string Locks = "sem-aviso-teclas", Next = "sem-aviso-musica", Mixer = "sem-mixer", Queue = "sem-fila",
        Player = "sem-player", Clock = "sem-relogio";
    const string Lang = "idioma=";
    static readonly string FilePath = Path.Combine(Relogio.Pasta, "preferencias.txt");
    static readonly HashSet<string> off = Load();

    static HashSet<string> Load()
    {
        try { if (File.Exists(FilePath)) return new HashSet<string>(File.ReadAllLines(FilePath)); }
        catch (Exception ex) { Relogio.Registrar(ex); }
        return new HashSet<string>();
    }

    public static bool On(string pref) { return !off.Contains(pref); }

    public static void Set(string pref, bool on)
    {
        if (on) off.Remove(pref); else off.Add(pref);
        Save();
    }

    // Nulo: segue o idioma do Windows.
    public static string Language
    {
        get { string s = off.FirstOrDefault(x => x.StartsWith(Lang)); return s == null ? null : s.Substring(Lang.Length); }
        set
        {
            off.RemoveWhere(x => x.StartsWith(Lang));
            if (value != null) off.Add(Lang + value);
            Save();
        }
    }

    static void Save()
    {
        try { File.WriteAllLines(FilePath, off.ToArray()); } catch (Exception ex) { Relogio.Registrar(ex); }
    }
}
