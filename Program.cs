using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;

class Program
{
    static NamedPipeClientStream discordPipe;

    static void Main(string[] args)
    {
        var stdin = Console.OpenStandardInput();
        var stdout = Console.OpenStandardOutput();
        
        while (true)
        {
            byte[] lenBytes = new byte[4];
            int read = stdin.Read(lenBytes, 0, 4);
            if (read < 4) break;
            
            int len = BitConverter.ToInt32(lenBytes, 0);
            byte[] msgBytes = new byte[len];
            int totalRead = 0;
            while (totalRead < len)
            {
                int r = stdin.Read(msgBytes, totalRead, len - totalRead);
                if (r == 0) Environment.Exit(0);
                totalRead += r;
            }
            
            string json = Encoding.UTF8.GetString(msgBytes);
            
            if (json.Contains("\"action\":\"connect\""))
            {
                string clientId = ExtractJsonString(json, "clientId");
                ConnectDiscord(clientId);
                SendResponse(stdout, "{\"state\":\"connected\"}");
            }
            else if (json.Contains("\"action\":\"activity\""))
            {
                string activityJson = ExtractJsonObject(json, "activity");
                if (activityJson != null && discordPipe != null && discordPipe.IsConnected)
                {
                    string payload = "{\"cmd\":\"SET_ACTIVITY\",\"args\":{\"pid\":" + System.Diagnostics.Process.GetCurrentProcess().Id + ",\"activity\":" + activityJson + "},\"nonce\":\"1\"}";
                    SendDiscordMessage(1, payload);
                }
            }
            else if (json.Contains("\"action\":\"clear\""))
            {
                if (discordPipe != null && discordPipe.IsConnected)
                {
                    string payload = "{\"cmd\":\"SET_ACTIVITY\",\"args\":{\"pid\":" + System.Diagnostics.Process.GetCurrentProcess().Id + "},\"nonce\":\"2\"}";
                    SendDiscordMessage(1, payload);
                }
            }
        }
    }
    
    static void ConnectDiscord(string clientId)
    {
        try {
            if (discordPipe != null) { discordPipe.Close(); discordPipe = null; }
            discordPipe = new NamedPipeClientStream(".", "discord-ipc-0", PipeDirection.InOut);
            discordPipe.Connect(2000);
            string handshake = "{\"v\":1,\"client_id\":\"" + clientId + "\"}";
            SendDiscordMessage(0, handshake);
        } catch {}
    }
    
    static void SendDiscordMessage(int opcode, string payload)
    {
        try {
            byte[] payloadBytes = Encoding.UTF8.GetBytes(payload);
            byte[] header = new byte[8];
            BitConverter.GetBytes(opcode).CopyTo(header, 0);
            BitConverter.GetBytes(payloadBytes.Length).CopyTo(header, 4);
            discordPipe.Write(header, 0, 8);
            discordPipe.Write(payloadBytes, 0, payloadBytes.Length);
        } catch {}
    }

    static void SendResponse(Stream stdout, string message)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(message);
        byte[] len = BitConverter.GetBytes(bytes.Length);
        stdout.Write(len, 0, 4);
        stdout.Write(bytes, 0, bytes.Length);
        stdout.Flush();
    }
    
    static string ExtractJsonString(string json, string key)
    {
        string search = "\"" + key + "\":\"";
        int idx = json.IndexOf(search);
        if (idx == -1) return "";
        idx += search.Length;
        int end = json.IndexOf("\"", idx);
        return json.Substring(idx, end - idx);
    }
    
    static string ExtractJsonObject(string json, string key)
    {
        string search = "\"" + key + "\":";
        int idx = json.IndexOf(search);
        if (idx == -1) return null;
        idx += search.Length;
        int braces = 0;
        for (int i = idx; i < json.Length; i++)
        {
            if (json[i] == '{') braces++;
            else if (json[i] == '}') {
                braces--;
                if (braces == 0) return json.Substring(idx, i - idx + 1);
            }
        }
        return null;
    }
}
