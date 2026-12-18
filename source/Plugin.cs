using System.Net.Sockets;
using BepInEx;
using System.Net;
using System.Text;
using System.Threading;
using System;
using System.IO;
using UnityEngine;
namespace RainWorldApi;
[BepInPlugin("vink_rw_API","RW_API","0.1.0")]
public class RW_API: BaseUnityPlugin
{
    private readonly object inp_lock = new object();
    //eventualy il make it so u can override specifc inputs
    int x_override = 0;
    private bool isinit;
    private void Awake()
    {
    Logger.LogInfo("RW_API started!");
    Thread server = new Thread(rw_api_server);
    server.IsBackground = true;
    server.Start();
    }
    private void rw_api_server()
        {
            //i will problably make the port configurable with a remix menu but thats for another day
            const int port = 8888;
            var listener = new TcpListener(IPAddress.Loopback, port);

            Logger.LogInfo($"Starting RW_API TCP Server on port {port}...");
            listener.Start();

            while (true)
            {
                Logger.LogInfo("Waiting for a connection...");
                var client = listener.AcceptTcpClient();
                Logger.LogInfo("RW_API Client connected!");
                var stream = client.GetStream();
                var message = new StreamReader(stream);
                try
                {
                    var line = message.ReadLine();
                    while (line != null)
                    {
                        if (int.TryParse(line.Trim(), out int Parsed))
                        {
                            lock (inp_lock)
                                {
                                    x_override = Parsed;
                                }
                        }
                        else
                        {
                            //if u trigger this check ur spelling yo
                            Logger.LogInfo("Client sent invalid data");
                        }
                            line = message.ReadLine();
                    }
                }
                catch (IOException)
                {
                    Logger.LogInfo("Client disconnected abruptly");
                }
                Logger.LogInfo("Connection lost");
                client.Close();
            }
        }
        private void OnEnable()
        {
            if (isinit) return;
            isinit = true;
            On.Player.checkInput += player_input_override;

        }
        private void OnDisable()
    {
        if (!isinit) return;
        isinit = false;
        On.Player.checkInput -= player_input_override;
    }

    private void player_input_override(On.Player.orig_checkInput orig, Player self)
    {
        orig(self);
        lock (inp_lock)
        {
        self.input[0].x = x_override;
        }
    }
    
    
}
