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
    public class header

    {
        //all commands need to have a message id and com so that the server can proccess them properly
        public int message_id;
        public string com;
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
    [Serializable]
    public class def_response
    {
        //def for default not define
        //Server responsds to most commands with its original message_id, whether it was successful(ok), and if it failed the reason aswell
        public int message_id;
        public int ok;
        public string error;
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
                var reader = new StreamReader(stream);
                var writer = new StreamWriter(stream);
                writer.AutoFlush = true;
                try
                {
                    var line = reader.ReadLine();
                    while (line != null)
                    {
                        int ok = 0;
                        string error = "";
                        string rjson;
                        //make ur client start w an id of 1 so if u ever get a response with an id of 0 u can tell smth is wrong
                        int msg_id = 0;
                        try
                        {
                            lock (inp_lock)
                            {
                                var msg_header = JsonUtility.FromJson<header>(line);
                                    if (msg_header != null)
                                    {
                                        msg_id = msg_header.message_id;
                                        if (msg_header.com != null)
                                        {
                                            switch(msg_header.com)
                                            {
                                                case ("set_p_inp"):
                                                    var msg_data = JsonUtility.FromJson<set_p_inp>(line);
                                                    input_overrides[msg_data.player] = msg_data;
                                                    ok = 1;
                                                    break;
                                                default:
                                                    error = "non existant command";
                                                    Logger.LogInfo("Client sent command that doesn't exist!");
                                                    break;
                                            }                                            
                                        }
                                        else
                                        {
                                            error = "no command specificed";
                                            Logger.LogInfo("No command was specified!");
                                        }
                                    }
                                    else
                                    {
                                        error = "empty msg recieved";
                                        Logger.LogInfo("Empty msg recieved!");
                                    }
                            }
                        }
                        catch (ArgumentException)
                        {
                            error = "invalid data";
                            Logger.LogInfo("Invalid data recieved");
                        }
                        switch(ok)
                        {
                            case (1):
                                error = "";
                                break;
                            case (0):
                                if (error == "")
                                {
                                    //if you trigger this you've got some head scratching to do
                                    error = "unknown and uncaught";
                                }
                                break;
                            default:
                                error = "ok range problem(not your fault)";
                                Logger.LogInfo("how did we get here?");
                                break;
                        }
                        var response = new def_response{message_id = msg_id, ok = ok, error = error};
                        rjson = JsonUtility.ToJson(response);
                        writer.WriteLine(rjson);
                        line = reader.ReadLine();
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
