using System.Net.Sockets;
using BepInEx;
using System.Net;
using System.Threading;
using System;
using System.IO;
using UnityEngine;
using System.Collections.Generic;
namespace RainWorldApi;
[BepInPlugin("rw_API","RW_API","0.1.5")]
public class RW_API_MAIN: BaseUnityPlugin
{
    TcpClient client;

    TcpListener listener;
    volatile bool running = true;

    Thread server;
    
    private readonly object inp_lock = new object();
    private readonly object get_player_lock = new object();

    private readonly object level_lock = new object();

    private readonly object object_lock = new object();
    Dictionary<int, set_p_inp> input_overrides = new Dictionary<int, set_p_inp>();

    Dictionary<int, get_p_inp> player_inp = new Dictionary<int, get_p_inp>();
    Dictionary<int, get_p_data> player_data = new Dictionary<int, get_p_data>();

    Dictionary<int, set_p_data> p_d_overrides = new Dictionary<int, set_p_data>();
    //if i ever need it i'll problably change the dict to store more than the data for the geo command but since i don't see a use case yet i'll only store geo for now.
    
    //i think im going to change the naming to have room be used for dict names and big stuff like that while level is used on the inside.
    Dictionary<string, get_room_geo> level = new Dictionary<string, get_room_geo>();

    Dictionary<string, lvl_objects> room_objects = new Dictionary<string, lvl_objects>();
    private bool isinit;

    private string current_lvl;
    private void Awake()
    {
    Logger.LogInfo("RW_API started!");
    server = new Thread(rw_api_server);
    server.IsBackground = true;
    server.Start();
    }
[Serializable]
    public class get_room_geo

    {
        //all commands need to have a message id and com so that the server can proccess them properly
        public int message_id;

        public int ok;
        public string error;
        public string level;

        public int width;

        public int height;

        public int[] level_geo;
        public int[] level_pole_geo;

    }

[Serializable]
    public class lvl_objects

    {
        //i just copied everything that was dark green/blue onto this. i feel il prob miss smth but il add stuff as it becomes important
        public int message_id;

        public int ok;
        public string error;

        public string level;

        public List<int> id = new List<int>();
        public List<string> type = new List<string>();

        public List<float> x = new List<float>();

        public List<float> y = new List<float>();

        public List<float> xv = new List<float>();
        public List<float> yv = new List<float>();

        public List<float> airFriction = new List<float>();

        public List<float> buoyancy = new List<float>();

        // //they might have made a typo while defining this but until i confirm il leave it as it is
        public List<float> current_affectiveness = new List<float>();
        public List<float> e_r_gravity = new List<float>();

        public List<float> Submersion = new List<float>();

        public List<float> TotalMass = new List<float>();

        public List<float> VisibilityBonus = new List<float>();
        public List<float> waterFriction = new List<float>();

        //public List<float> windAffectiveness = new List<float>();

        public List<bool> Buried = new List<bool>();
        public List<bool> CollideWithObjects = new List<bool>();

        public List<bool> CollideWithSlopes = new List<bool>();

        public List<bool> CollideWithTerrain = new List<bool>();

        public List<bool> GoThroughFloors = new List<bool>();

        // public bool[]  SandstormImmune;

        // public bool[] WantsToBurrow;

    }
     
    [Serializable]
    public class header

    {
        //all commands need to have a message id and com so that the server can proccess them properly
        public int message_id;
        public string com;
    }

    [Serializable]
    public class headerandplayer

    {
        //all commands need to have a message id and com so that the server can proccess them properly
        public int message_id;
        public string com;
        public int player;
    }
    [Serializable]
    public class headerandlevel

    {
        //all commands need to have a message id and com so that the server can proccess them properly
        public int message_id;
        public string com;
        public string level;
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
    public class get_p_inp
    {
        //a value of 2 means no override. the client is supposed to handle it so make sure to do this if ur making one.
        public int message_id;
        public int ok;
        public string error;
        public int player;

        public int x;

        public int y;

        public bool jmp;

        public bool thrw;

        public bool pckp;
        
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

     [Serializable]
    public class get_p_data
    {
        public int message_id;
        public int ok;
        public int player;
        public string error;

        public float x1;

        public float y1;

        public float x2;

        public float y2;

        public float x1v;

        public float y1v;

        public float x2v;

        public float y2v;

        public int stunned;

        public string[] inventory;

        public bool dead;
        public int food;

        public int max_food;

        public string stomach;

        public string bodymode;

        public string anim;

        public int anim_frame;
        
    }

        public class set_p_data
    {
        //unfinished. i have a feeling modifying player invs, modes, and anims will be hard so im setting them aside.
        //made the partial string as a cheap workaround to do partial overrides. im sure theres a better way but it shouldn't become problamatic.
        public int message_id;
        public int ok;
        public int player;
        public string error;

        public float x1;

        public float y1;

        public float x2;

        public float y2;

        public float x1v;

        public float y1v;

        public float x2v;

        public float y2v;

        public int stunned;

        //public string[] inventory;

        public bool dead;
        public int food;

        public int max_food;

        public bool persistent;

        public string partial;

        // public string stomach;

        //public string bodymode;

       // public string anim;

       // public int anim_frame;
        
    }

    private void rw_api_server()
        {
            //i will problably make the port configurable with a remix menu but thats for another day
            const int port = 8888;
            listener = new TcpListener(IPAddress.Loopback, port);

            Logger.LogInfo($"Starting RW_API TCP Server on port {port}...");
            listener.Start();

            while (running)
            {
                Logger.LogInfo("Waiting for a connection...");
                try
                {
                    client = listener.AcceptTcpClient();
                }
                catch (SocketException)
                {
                    break;
                }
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
                        string msg_type = "";
                        int ok = 0;
                        string error = "";
                        string rjson = "";
                        //make ur client start w an id of 1 so if u ever get a response with an id of 0 u can tell smth is wrong
                        int msg_id = 0;
                        try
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
                                            lock (inp_lock)
                                            {
                                                //removed the if because it wont fail if the player doesnt exist
                                                var msg_data = JsonUtility.FromJson<set_p_inp>(line);
                                                //if (input_overrides.TryGetValue(msg_data.player, out var com))
                                                //{
                                                
                                                msg_type = "set_command";
                                                input_overrides[msg_data.player] = msg_data;
                                                ok = 1;
                                                //}
                                                //else
                                                //{
                                                //     error = "player doesn't exist";
                                                //    Logger.LogInfo("Client specified non existant player!");
                                                //}
                                            }
                                            break;
                                        case ("get_p_info"):
                                            lock (get_player_lock)
                                            {
                                                var msg_data = JsonUtility.FromJson<get_p_data>(line);
                                                if (player_data.TryGetValue(msg_data.player, out var com))
                                                {
                                                    msg_type = "send_info";
                                                    player_data[com.player].message_id = msg_header.message_id;
                                                    player_data[com.player].player = msg_data.player;
                                                    player_data[com.player].ok = 1;
                                                    ok = 1;
                                                    rjson = JsonUtility.ToJson(player_data[msg_data.player]);
                                                }
                                                else
                                                {
                                                    error = "player doesn't exist";
                                                    Logger.LogInfo("Client specified non existant player!");
                                                }
                                                
                                            }
                                            break;
                                        case ("set_p_info"):
                                            lock (get_player_lock)
                                            {
                                                var msg_data = JsonUtility.FromJson<set_p_data>(line);
                                                if (player_data.TryGetValue(msg_data.player, out var com))
                                                {
                                                    msg_type = "set_command";
                                                    //partial string should have a length of 12
                                                    if (msg_data.partial.Length > 12)
                                                    {
                                                        error = "partial string was too long";
                                                        Logger.LogInfo("Client specified long partial string!");
                                                    }
                                                    else
                                                    {
                                                        if (msg_data.partial.Length == 12)
                                                        {
                                                            p_d_overrides[msg_data.player] = msg_data;
                                                            ok = 1;
                                                        }
                                                        else
                                                        {
                                                            error = "partial string was too short";
                                                            Logger.LogInfo("Client specified short partial string!");
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    error = "player doesn't exist";
                                                    Logger.LogInfo("Client specified non existant player!");
                                                }
                                                
                                            }
                                            break;
                                        case ("get_p_inp"):
                                            lock (inp_lock)
                                            {
                                                var msg_data = JsonUtility.FromJson<headerandplayer>(line);
                                                if (player_inp.TryGetValue(msg_data.player, out var com))
                                                {
                                                    msg_type = "send_info";
                                                    player_inp[com.player].message_id = msg_data.message_id;
                                                    player_inp[com.player].ok = 1;
                                                    ok = 1;
                                                    rjson = JsonUtility.ToJson(player_inp[msg_data.player]);
                                                }
                                                else
                                                {
                                                    error = "player doesn't exist";
                                                    Logger.LogInfo("Client specified non existant player!");
                                                }
                                                
                                            }
                                            break;
                                        case ("get_lvl"):
                                            lock (level_lock)
                                            {
                                            var msg_data = JsonUtility.FromJson<headerandlevel>(line);
                                                if (string.IsNullOrEmpty(current_lvl))
                                                {
                                                    error = "player hasn't entered a lvl";
                                                    Logger.LogInfo("Client asked for level before the player entered one!");
                                                }
                                                else
                                                {
                                                    if (string.IsNullOrEmpty(msg_data.level))
                                                    {
                                                            msg_type = "send_info";
                                                        level[current_lvl].message_id = msg_data.message_id;
                                                        level[current_lvl].ok = 1;
                                                        ok = 1;
                                                        rjson = JsonUtility.ToJson(level[current_lvl]);
                                                    }

                                                    else if (level.TryGetValue(msg_data.level, out var com))
                                                    {
                                                        msg_type = "send_info";
                                                        com.message_id = msg_data.message_id;
                                                        com.ok = 1;
                                                        ok = 1;
                                                        rjson = JsonUtility.ToJson(com);
                                                    }

                                                    else
                                                    {
                                                        error = "level doesn't exist/isn't loaded";
                                                        Logger.LogInfo("Client specified unloaded level!");
                                                    }
                                                }
                                            }
                                            break;
                                        case ("get_room_objs"):
                                            lock (object_lock)
                                            {
                                                var msg_data = JsonUtility.FromJson<headerandlevel>(line);
                                                string r_name = string.IsNullOrEmpty(msg_data.level) ? current_lvl : msg_data.level;
                                                if (string.IsNullOrEmpty(current_lvl))
                                                {
                                                    error = "no rooms are loaded";
                                                    Logger.LogInfo("Client asked for room_objects before any were loaded!");
                                                }
                                                else if (room_objects.TryGetValue(r_name, out var com))
                                                {
                                                    msg_type = "send_info";
                                                    com.message_id = msg_data.message_id;
                                                    com.ok = 1;
                                                    ok = 1;
                                                    rjson = JsonUtility.ToJson(com);
                                                }

                                                else
                                                {
                                                    error = "room doesn't exist/isn't loaded";
                                                    Logger.LogInfo("Client specified unloaded room!");
                                                }
                                            }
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
                        if (error == "")
                        {
                            switch(msg_type)
                            {
                                case("send_info"):
                                    break;
                                default:
                                    rjson = JsonUtility.ToJson(new def_response{message_id = msg_id, ok = ok, error = error});
                                    break;

                            }
                        }
                        else
                        {
                            rjson = JsonUtility.ToJson(new def_response{message_id = msg_id, ok = ok, error = error});
                        }
                        writer.WriteLine(rjson);
                        line = reader.ReadLine();
                    }
                }
                catch (IOException)
                {
                    Logger.LogInfo("Client disconnected abruptly");
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                Logger.LogInfo("Connection lost");
                client.Close();
                //I could make it clear override info but honestly i prefer manual release(mabye il add client configurable settings?)
                lock (inp_lock)
                {
                    input_overrides.Clear();
                }
                
            }
            Logger.LogInfo("RW_API server closed");
        }
        private void OnEnable()
        {
            if (isinit) return;
            isinit = true;
            On.Player.checkInput += player_input_override;
            On.Player.Update += get_player_info;
            On.Room.Update += room_contents;

        }
        private void OnDisable()
    {
        if (!isinit) return;
        isinit = false;
        On.Player.checkInput -= player_input_override;
        On.Player.Update -= get_player_info;
        On.Room.Update -= room_contents;
    }
        private void OnApplicationQuit()
    {
        Logger.LogInfo("Shutting down RW_API");
        running = false;
        listener?.Stop();
        client?.Close();
        server.Join(1000);
    }

    private void player_input_override(On.Player.orig_checkInput orig, Player self)
    {
        orig(self);
        lock (inp_lock)
        {
            var player_num = self.playerState.playerNumber;
            player_inp[player_num] = new get_p_inp();
            player_inp[player_num].player = player_num;
            player_inp[player_num].x = self.input[0].x;
            player_inp[player_num].y = self.input[0].y;
            player_inp[player_num].jmp = self.input[0].jmp;
            player_inp[player_num].thrw = self.input[0].thrw;
            player_inp[player_num].pckp = self.input[0].pckp;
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
    private void get_player_info(On.Player.orig_Update orig, Player self, bool eu)
    {
        orig(self, eu);
        lock (get_player_lock)
        {
            var player_num = self.playerState.playerNumber;
            player_data[player_num] = new get_p_data();
            //lwk need a check to make sure the override exists in dict
            var player_r = player_data[player_num];
            if (!p_d_overrides.ContainsKey(player_num))
            {
                p_d_overrides[player_num] = new set_p_data();
                p_d_overrides[player_num].partial = "ffffffffffff";
            }
            var player_s = p_d_overrides[player_num];
            player_r.player = player_num;
            player_r.x1 = self.bodyChunks[0].pos.x;
            player_r.y1 = self.bodyChunks[0].pos.y;
            player_r.x2 = self.bodyChunks[1].pos.x;
            player_r.y2 = self.bodyChunks[1].pos.y;
            player_r.x1v = self.bodyChunks[0].vel.x;
            player_r.y1v = self.bodyChunks[0].vel.y;
            player_r.x2v = self.bodyChunks[1].vel.x;
            player_r.y2v = self.bodyChunks[1].vel.y;
            player_r.stunned = self.stun;
            player_r.dead = self.dead;
            //if you have more than 2 hands somehow? i hope there arent any mods that add extra stomach slots
            player_r.inventory = new string[self.grasps.Length];
            for(int i = 0; i < self.grasps.Length; i++)
            {
                if (self.grasps[i] != null)
                {
                    player_r.inventory[i] = self.grasps[i].grabbed.abstractPhysicalObject.type.value;
                }
                else
                {
                    player_r.inventory[i] = "";
                }
            }
            if (self.objectInStomach != null)
            {
                player_r.stomach = self.objectInStomach.type.value;
            }
            else
            {
                player_r.stomach = "";
            }
            player_r.food = self.FoodInStomach;
            player_r.max_food = self.MaxFoodInStomach;
            player_r.bodymode = self.bodyMode.value;
            player_r.anim = self.animation.value;
            player_r.anim_frame = self.animationFrame;

            //Abt to write the data OVERRIDES part of the hook
            player_s.player = player_num;
            if (player_s.partial[0] == 't')
            {
            self.bodyChunks[0].pos.x = player_s.x1;    
            }
            
            if (player_s.partial[1] == 't')
            {
            self.bodyChunks[0].pos.y = player_s.y1;    
            }
        
            if (player_s.partial[2] == 't')
            {
            self.bodyChunks[1].pos.x = player_s.x2;    
            }
            if (player_s.partial[3] == 't')
            {
            self.bodyChunks[1].pos.y = player_s.y2;    
            }
            if (player_s.partial[4] == 't')
            {
            self.bodyChunks[0].vel.x = player_s.x1v;    
            }
            if (player_s.partial[5] == 't')
            {
            self.bodyChunks[0].vel.y = player_s.y1v;    
            }
            if (player_s.partial[6] == 't')
            {
            self.bodyChunks[1].vel.x = player_s.x2v;    
            }
            if (player_s.partial[7] == 't')
            {
            self.bodyChunks[1].vel.y = player_s.y2v;    
            }
            if (player_s.partial[8] == 't')
            {
            self.stun = player_s.stunned;    
            }
            if (player_s.partial[9] == 't')
            {
            //self.dead = player_s.dead;    
            //unfortunately setting dead to true doesn't actually kill you so i'm going to have to do it some other way
            }
            if (player_s.partial[10] == 't')
            {
            self.stun = player_s.food;    
            }
            if (player_s.partial[11] == 't')
            {
            self.stun = player_s.max_food;    
            }

            if (player_s.persistent == false)
            {
                player_s = new set_p_data();
                p_d_overrides[player_num].partial = "ffffffffffff";
            }
            //handles get_level()
            if (self.room != null)
            {
                lock (level_lock)
                {
                    current_lvl = self.room.abstractRoom.name;
                    if (!level.ContainsKey(self.room.abstractRoom.name))
                    {
                        string room_name = self.room.abstractRoom.name;
                        level[room_name] = new get_room_geo();
                        int xs = self.room.TileWidth;
                        int ys = self.room.TileHeight;
                        int tile_val;
                        int pole_val;
                        level[room_name].level = room_name;
                        level[room_name].level_geo = new int [xs*ys];
                        level[room_name].level_pole_geo = new int [xs*ys];
                        level[room_name].width = xs;
                        level[room_name].height = ys;
                        for (int y = 0; y < ys; y++)
                        {
                            for (int x = 0; x < xs; x++)
                            {
                                
                                int tile = (xs*y)+x;
                                tile_val = 0;
                                pole_val = 0;
                                int tile_type = (int) self.room.Tiles[x,y].Terrain;
                                tile_val = tile_type;
                                if (tile_type == 2)
                                {
                                    var dir = self.room.IdentifySlope(x,y);
                                    //if it stays at 2 that means it doesnt have an orientation meaning its a bugged tile
                                    if (dir == Room.SlopeDirection.UpLeft)
                                    {
                                        tile_val += 3;
                                    }

                                    else if (dir == Room.SlopeDirection.UpRight)
                                    {
                                        tile_val += 4;
                                    }

                                    else if (dir == Room.SlopeDirection.DownLeft)
                                    {
                                        tile_val += 5;
                                    }

                                    else if (dir == Room.SlopeDirection.DownRight)
                                    {
                                        tile_val += 6;
                                    }
                                }

                                if (self.room.Tiles[x,y].horizontalBeam == true)
                                {
                                    pole_val += 1;
                                }

                                if (self.room.Tiles[x,y].verticalBeam == true)
                                {
                                    pole_val += 2;
                                }

                                level[room_name].level_geo[tile] = tile_val;
                                level[room_name].level_pole_geo[tile] = pole_val;
                            }
                        }
                    }
                }
            }
        }
    }
    private void room_contents(On.Room.orig_Update orig, Room self)
    {
        orig(self);
        lock (object_lock)
        {
            string room = self.abstractRoom.name;
            room_objects[room] = new lvl_objects();
            room_objects[room].level = room;
            foreach (var layer in self.physicalObjects)
            {
                foreach (var obj in layer)
                {
                    room_objects[room].id.Add(obj.abstractPhysicalObject.ID.number);
                    room_objects[room].type.Add(obj.abstractPhysicalObject.type.value);

                    room_objects[room].x.Add(obj.firstChunk.pos.x);
                    room_objects[room].y.Add(obj.firstChunk.pos.y);
                    room_objects[room].xv.Add(obj.firstChunk.vel.x);
                    room_objects[room].yv.Add(obj.firstChunk.vel.y);
                    room_objects[room].airFriction.Add(obj.airFriction);
                    room_objects[room].buoyancy.Add(obj.buoyancy);
                    room_objects[room].current_affectiveness.Add(obj.currentAffectiveness);
                    room_objects[room].e_r_gravity.Add(obj.EffectiveRoomGravity);
                    room_objects[room].Submersion.Add(obj.Submersion);
                    room_objects[room].TotalMass.Add(obj.TotalMass);
                    room_objects[room].VisibilityBonus.Add(obj.VisibilityBonus);
                    room_objects[room].waterFriction.Add(obj.waterFriction);
                    room_objects[room].Buried.Add(obj.Buried);
                    room_objects[room].CollideWithObjects.Add(obj.CollideWithObjects);
                    room_objects[room].CollideWithSlopes.Add(obj.CollideWithSlopes);
                    room_objects[room].CollideWithTerrain.Add(obj.CollideWithTerrain);
                    room_objects[room].GoThroughFloors.Add(obj.GoThroughFloors);
                }
            }
        }
    }
}