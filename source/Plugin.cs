using System.Net.Sockets;
using BepInEx;
using System.Net;
using System.Threading;
using System;
using System.IO;
using UnityEngine;
using System.Collections.Generic;
namespace RainWorldApi;
[BepInPlugin("vink_rw_API","RW_API","0.1.0")]
public class RW_API: BaseUnityPlugin
{
    private readonly object inp_lock = new object();
    Dictionary<int, set_p_inp> input_overrides = new Dictionary<int, set_p_inp>();
    private bool isinit;
    private void Awake()
    {
    Logger.LogInfo("RW_API started!");
    Thread server = new Thread(rw_api_server);
    server.IsBackground = true;
    server.Start();
    }

     
    
    [Serializable]
    public class set_p_inp
    {
        //a value of 2 means no override. the client is supposed to handle it so make sure to do this if ur making one.
        public int message_id;
        public string com;
        public int player;

        public int x;

        public int y;

        public int jmp;

        public int thrw;

        public int pckp;
        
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
                        try
                        {
                            lock (inp_lock)
                            {
                            var client_msg = JsonUtility.FromJson<set_p_inp>(line);
                            if (client_msg != null)
                                {
                                    if (client_msg != null)
                                    {
                                        if (client_msg.com != null)
                                        {
                                            switch(client_msg.com)
                                            {
                                                case ("set_p_inp"):
                                                    input_overrides[client_msg.player] = client_msg;
                                                    break;
                                                default:
                                                Logger.LogInfo("Client sent command that doesn't exist!");
                                                break;

                                    
                                            }
                                        }
                                        else
                                        {
                                            Logger.LogInfo("No command was specified!");
                                        }
                                    }
                                    else
                                    {
                                        Logger.LogInfo("Empty msg recieved!");
                                    }
                                }
                            }
                        }
                        catch (ArgumentException)
                        {
                            Logger.LogInfo("Invalid data recieved");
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
                lock (inp_lock)
                {
                    input_overrides.Clear();
                }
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
            if (input_overrides.TryGetValue(self.playerState.playerNumber, out var player))
            {
                //the python client auto translates no override to 2 to save work here
                if (player.x != 2)
                {
                self.input[0].x = player.x;
                }
                if (player.y != 2)
                {
                self.input[0].y = player.y;
                }
                if (player.jmp != 2)
                {
                bool jmp = player.jmp == 1;
                self.input[0].jmp = jmp;
                }
                if (player.thrw != 2)
                {
                    bool thrw = player.thrw == 1;
                self.input[0].thrw = thrw;
                }
                if (player.pckp != 2)
                {
                    bool pckp = player.pckp == 1;
                self.input[0].pckp = pckp;
                }
            }
        }
    }
    
    
}
