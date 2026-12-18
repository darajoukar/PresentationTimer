using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public class HttpCall
{
    public string Method, Path;
    public string Body = "";
    public int BodyLength;
    public readonly Dictionary<string, string> Query = new Dictionary<string, string>();

    public string Get(string name)
    {
        string value;
        return Query.TryGetValue(name, out value) ? value : "";
    }

    // The request line and headers, without the blank line; null if this is not a request the page makes.
    public static HttpCall Parse(string head)
    {
        string[] lines = head.Split(new[] { "\r\n" }, StringSplitOptions.None);
        string[] first = lines[0].Split(' ');
        if (first.Length != 3 || !first[2].StartsWith("HTTP/1.", StringComparison.Ordinal) || !first[1].StartsWith("/", StringComparison.Ordinal)) return null;
        if (first[0] != "GET" && first[0] != "POST") return null;
        HttpCall call = new HttpCall();
        call.Method = first[0];
        int question = first[1].IndexOf('?');
        call.Path = question < 0 ? first[1] : first[1].Substring(0, question);
        if (question >= 0)
            foreach (string pair in first[1].Substring(question + 1).Split('&'))
            {
                int equals = pair.IndexOf('=');
                if (equals > 0) call.Query[pair.Substring(0, equals)] = Uri.UnescapeDataString(pair.Substring(equals + 1));
            }
        for (int i = 1; i < lines.Length; i++)
        {
            int colon = lines[i].IndexOf(':');
            if (colon < 0 || !lines[i].Substring(0, colon).Equals("Content-Length", StringComparison.OrdinalIgnoreCase)) continue;
            if (!int.TryParse(lines[i].Substring(colon + 1).Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out call.BodyLength)) return null;
        }
        return call;
    }
}

public class HttpReply
{
    public int Status = 200;
    public string Type = "text/plain; charset=utf-8";
    public byte[] Body = new byte[0];

    public static HttpReply Text(int status, string text)
    {
        HttpReply reply = new HttpReply();
        reply.Status = status;
        reply.Body = Encoding.UTF8.GetBytes(text);
        return reply;
    }

    public static HttpReply Of(string type, byte[] body)
    {
        HttpReply reply = new HttpReply();
        reply.Type = type;
        reply.Body = body;
        return reply;
    }
}

// A small HTTP server for the web control page. TcpListener needs no admin rights, unlike HttpListener.
// Every request must carry the key; without it the server does nothing.
public class WebServer
{
    private const int MaxHead = 8 * 1024;
    private const int MaxBody = 64 * 1024;
    private const int MaxConnections = 16;
    private const int TimeoutMs = 5000;

    private readonly string _key;
    private readonly Func<HttpCall, HttpReply> _handler;
    private readonly TcpListener _listener;
    private int _connections;
    private volatile bool _stopped;

    // Throws SocketException if the port is taken.
    public WebServer(int port, string key, Func<HttpCall, HttpReply> handler)
    {
        _key = key;
        _handler = handler;
        _listener = new TcpListener(IPAddress.Any, port);
        _listener.ExclusiveAddressUse = true;
        _listener.Start();
        Thread thread = new Thread(Accept);
        thread.IsBackground = true;
        thread.Start();
    }

    public void Stop()
    {
        _stopped = true;
        _listener.Stop();
    }

    private void Accept()
    {
        while (!_stopped)
        {
            TcpClient client;
            try { client = _listener.AcceptTcpClient(); }
            catch (SocketException) { if (_stopped) return; Thread.Sleep(100); continue; }
            catch (ObjectDisposedException) { return; }
            catch (InvalidOperationException) { return; } // stopped between the check and the call
            if (Interlocked.Increment(ref _connections) > MaxConnections)
            {
                Interlocked.Decrement(ref _connections);
                client.Close();
                continue;
            }
            ThreadPool.QueueUserWorkItem(delegate { Serve(client); });
        }
    }

    private void Serve(TcpClient client)
    {
        try
        {
            using (client)
            using (NetworkStream stream = client.GetStream())
            {
                stream.ReadTimeout = TimeoutMs;
                stream.WriteTimeout = TimeoutMs;
                HttpCall call = Read(stream);
                HttpReply reply = call == null ? HttpReply.Text(400, "Bad request")
                    : !SameText(call.Get("k"), _key) ? HttpReply.Text(403, Strings.WebWrongKey)
                    : Answer(call);
                Write(stream, reply);
            }
        }
        catch (IOException) { } // the phone went away or was too slow
        catch (SocketException) { }
        catch (ObjectDisposedException) { }
        finally { Interlocked.Decrement(ref _connections); }
    }

    private HttpReply Answer(HttpCall call)
    {
        // Any failure here must stay here: an exception on a pool thread would close the timer in the middle of a talk.
        try { return _handler(call); }
        catch (Exception ex) { return HttpReply.Text(500, ex.Message); }
    }

    private static HttpCall Read(Stream stream)
    {
        Stopwatch watch = Stopwatch.StartNew(); // a limit on the whole request, against slow drips
        byte[] buffer = new byte[MaxHead];
        int length = 0;
        int end;
        while ((end = IndexOfBlankLine(buffer, length)) < 0)
        {
            if (length == buffer.Length || watch.ElapsedMilliseconds > TimeoutMs) return null;
            int read = stream.Read(buffer, length, buffer.Length - length);
            if (read == 0) return null;
            length += read;
        }
        HttpCall call = HttpCall.Parse(Encoding.ASCII.GetString(buffer, 0, end));
        if (call == null || call.BodyLength > MaxBody) return null;
        byte[] body = new byte[call.BodyLength];
        int have = Math.Min(length - end - 4, body.Length);
        Array.Copy(buffer, end + 4, body, 0, have);
        while (have < body.Length)
        {
            if (watch.ElapsedMilliseconds > TimeoutMs) return null;
            int read = stream.Read(body, have, body.Length - have);
            if (read == 0) return null;
            have += read;
        }
        call.Body = Encoding.UTF8.GetString(body);
        return call;
    }

    private static int IndexOfBlankLine(byte[] buffer, int length)
    {
        for (int i = 0; i + 3 < length; i++)
            if (buffer[i] == 13 && buffer[i + 1] == 10 && buffer[i + 2] == 13 && buffer[i + 3] == 10) return i;
        return -1;
    }

    private static void Write(Stream stream, HttpReply reply)
    {
        string reason = reply.Status == 200 ? "OK" : reply.Status == 403 ? "Forbidden" : reply.Status == 404 ? "Not Found" : reply.Status == 500 ? "Internal Server Error" : "Bad Request";
        // The key is in the address, so it must not leak to other sites or caches.
        string head = "HTTP/1.1 " + reply.Status + " " + reason + "\r\n"
            + "Content-Type: " + reply.Type + "\r\n"
            + "Content-Length: " + reply.Body.Length + "\r\n"
            + "Cache-Control: no-store\r\n"
            + "Referrer-Policy: no-referrer\r\n"
            + "X-Content-Type-Options: nosniff\r\n"
            + "X-Frame-Options: DENY\r\n"
            + "Content-Security-Policy: default-src 'none'; connect-src 'self'; img-src blob: data:; style-src 'unsafe-inline'; script-src 'unsafe-inline'\r\n"
            + "Connection: close\r\n\r\n";
        byte[] bytes = Encoding.ASCII.GetBytes(head);
        stream.Write(bytes, 0, bytes.Length);
        stream.Write(reply.Body, 0, reply.Body.Length);
        stream.Flush();
    }

    // Compares every character, so the time taken says nothing about how much was right.
    public static bool SameText(string a, string b)
    {
        int difference = a.Length ^ b.Length;
        for (int i = 0; i < a.Length; i++) difference |= a[i] ^ b[i % Math.Max(1, b.Length)];
        return difference == 0 && b.Length > 0;
    }

    // This computer's addresses on the local network; those with a gateway (the real network, not virtual adapters) come first.
    // A network adapter's name can be anything; these characters separate the parts of web.txt.
    public static string CleanName(string name) { return name.Replace('|', ' ').Replace(',', ' ').Replace('=', ' ').Trim(); }

    public static List<string> Addresses()
    {
        List<string> first = new List<string>();
        List<string> others = new List<string>();
        List<string> virtuals = new List<string>();
        foreach (NetworkInterface adapter in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (adapter.OperationalStatus != OperationalStatus.Up || adapter.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
            IPInterfaceProperties properties = adapter.GetIPProperties();
            foreach (UnicastIPAddressInformation address in properties.UnicastAddresses)
            {
                if (address.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                string ip = address.Address.ToString();
                if (ip.StartsWith("169.254.", StringComparison.Ordinal)) continue; // no network
                // A VPN has a gateway too, but phones cannot reach it.
                bool real = adapter.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 || adapter.NetworkInterfaceType == NetworkInterfaceType.Ethernet;
                (!real ? virtuals : properties.GatewayAddresses.Count > 0 ? first : others).Add(ip + "=" + CleanName(adapter.Name));
            }
        }
        first.AddRange(others);
        first.AddRange(virtuals);
        return first;
    }
}
