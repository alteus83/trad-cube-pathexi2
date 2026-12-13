// WarClanITA - avvio della traduzione italiana di Path of Exile 2.
// Apre la finestra (strumenti\installatore.ps1) con PowerShell, senza console.
using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

static class Avvio
{
    [STAThread]
    static void Main()
    {
        string qui = AppDomain.CurrentDomain.BaseDirectory;
        string script = Path.Combine(qui, "strumenti", "installatore.ps1");
        if (!File.Exists(script))
        {
            MessageBox.Show("Non trovo la cartella «strumenti».\nEstrai tutto lo zip in una cartella e avvia il programma da lì (da dentro lo zip non funziona).",
                "WarClanITA", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        string ps = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), @"WindowsPowerShell\v1.0\powershell.exe");
        if (!File.Exists(ps)) ps = "powershell.exe";
        var psi = new ProcessStartInfo(ps, "-NoProfile -ExecutionPolicy Bypass -STA -WindowStyle Hidden -File \"" + script + "\"");
        psi.UseShellExecute = false;
        psi.CreateNoWindow = true;
        psi.WorkingDirectory = qui;
        try { Process.Start(psi); }
        catch (Exception e)
        {
            MessageBox.Show("Non riesco ad avviare PowerShell: " + e.Message, "WarClanITA", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
