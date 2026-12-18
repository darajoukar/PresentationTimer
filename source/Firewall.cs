using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;

// Whether Windows Firewall lets phones reach the web page, and the rule that allows it.
// Reading needs no special rights; adding the rule needs an administrator's yes on this computer.
public static class Firewall
{
    private const string RulesKey = @"SYSTEM\CurrentControlSet\Services\SharedAccess\Parameters\FirewallPolicy\FirewallRules";
    private const int Domain = 1, Private = 2, Public = 4;

    // shortcut: ignores Group Policy rules and other firewalls; read the policy key too if a managed computer reports wrongly.
    public static bool Allows(int port)
    {
        object policy = Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FwPolicy2", true));
        int active = ActiveProfiles(policy);
        foreach (int profile in new[] { Domain, Private, Public })
            if ((active & profile) != 0 && !(bool)policy.GetType().InvokeMember("FirewallEnabled", BindingFlags.GetProperty, null, policy, new object[] { profile }))
                active &= ~profile; // the firewall is off there
        List<string> rules = new List<string>();
        using (RegistryKey key = Registry.LocalMachine.OpenSubKey(RulesKey))
            if (key != null) foreach (string name in key.GetValueNames()) rules.Add(key.GetValue(name) as string ?? "");
        return RulesAllow(rules, Application.ExecutablePath, port, active);
    }

    private static int ActiveProfiles(object policy)
    {
        return (int)policy.GetType().InvokeMember("CurrentProfileTypes", BindingFlags.GetProperty, null, policy, null);
    }

    // Rules look like "v2.33|Action=Allow|Active=TRUE|Dir=In|Protocol=6|Profile=Private|LPort=8080|App=C:\x.exe|Name=x|".
    // Every network type in use must be allowed, and one blocking rule beats all allowing ones.
    public static bool RulesAllow(IEnumerable<string> rules, string program, int port, int profiles)
    {
        int allowed = 0;
        foreach (string rule in rules)
        {
            bool active = false, inbound = false, allow = false, tcp = true, ours = false, otherOwner = false;
            bool hasPort = false, portMatches = false;
            int ruleProfiles = 0;
            foreach (string part in rule.Split('|'))
            {
                int equals = part.IndexOf('=');
                if (equals < 0) continue;
                string value = part.Substring(equals + 1);
                switch (part.Substring(0, equals))
                {
                    case "Active": active = value == "TRUE"; break;
                    case "Dir": inbound = value == "In"; break;
                    case "Action": allow = value == "Allow"; break;
                    case "Protocol": tcp = value == "6"; break;
                    case "Profile": ruleProfiles |= value == "Domain" ? Domain : value == "Private" ? Private : value == "Public" ? Public : 0; break;
                    case "LPort": hasPort = true; portMatches |= value == port.ToString(CultureInfo.InvariantCulture); break;
                    case "LPort2_10": hasPort = true; portMatches |= InRange(value, port); break;
                    case "App":
                        if (Environment.ExpandEnvironmentVariables(value).Equals(program, StringComparison.OrdinalIgnoreCase)) ours = true;
                        else otherOwner = true;
                        break;
                    case "Svc": case "AppPkgId": case "PFN": otherOwner = true; break;
                }
            }
            if (!active || !inbound || !tcp || otherOwner || (hasPort ? !portMatches : !ours)) continue;
            if (ruleProfiles == 0) ruleProfiles = Domain | Private | Public;
            if (allow) allowed |= ruleProfiles;
            else if ((ruleProfiles & profiles) != 0) return false;
        }
        return (profiles & ~allowed) == 0;
    }

    private static bool InRange(string range, int port)
    {
        string[] ends = range.Split('-');
        int from, to;
        return ends.Length == 2 && int.TryParse(ends[0], out from) && int.TryParse(ends[1], out to) && port >= from && port <= to;
    }

    // For this program only, on private networks, and on public ones only if this computer is on one now.
    // First removes the program's old rules: "Cancel" in Windows' own question leaves a blocking rule that would win.
    public static string AllowArguments(string program, bool onPublic)
    {
        return "/d /s /c \"netsh advfirewall firewall delete rule name=all dir=in program=\"" + program + "\""
            + " & netsh advfirewall firewall add rule name=\"Presentation Timer\" dir=in action=allow protocol=TCP profile=private,domain"
            + (onPublic ? ",public" : "") + " program=\"" + program + "\"\"";
    }

    // Shows Windows' administrator question; returns when the rule is added or the question is refused.
    public static void Allow()
    {
        object policy = Activator.CreateInstance(Type.GetTypeFromProgID("HNetCfg.FwPolicy2", true));
        ProcessStartInfo start = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "cmd.exe"),
            AllowArguments(Application.ExecutablePath, (ActiveProfiles(policy) & Public) != 0));
        start.Verb = "runas";
        start.UseShellExecute = true;
        start.WindowStyle = ProcessWindowStyle.Hidden;
        start.WorkingDirectory = Environment.SystemDirectory;
        try { using (Process process = Process.Start(start)) process.WaitForExit(); }
        catch (Win32Exception ex) { if (ex.NativeErrorCode != 1223) throw; } // refused
    }
}
