import socket
import json
import time

class ResponseError(Exception):
    pass
class rw_api:

    def __enter__(self):
        return self
    def __exit__(self, exc_type, value, traceback):
        self.rw.close()

    def __init__(self, port):
        self.port = port
        self.rw = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.rw.connect(("127.0.0.1", self.port))
        self.msg_id = 0
        self.reader = self.rw.makefile("r")
        self.lvl = {}
        self.lvl_objs = {}
        self.current_lvl = ""

    def handle_msg(self, sent):
        self.rw.sendall((json.dumps(sent) + "\n").encode())
        line = self.reader.readline()
        if line == "":
            raise ConnectionResetError("server unexpectedly disconnected!")
        else:
            got = json.loads(line)
            if not got["message_id"] == 0:
                if (sent["message_id"] == got["message_id"]):
                    if (got["ok"] == 1):
                        #success ig
                        return got
                    else:
                        if not (got["error"] == ""):
                            raise ResponseError(str(got["error"]))
                        else:
                            raise ResponseError("unknown/empty error!")
                else:
                    raise ResponseError("server returned message_id that didn't match")
            else:
                #this and unknown error are problably the scariest errors you can get
                raise ResponseError("server failed to proccess message" + ' & "' + str(got["error"]) + '"')


    def set_p_inp(self, player: int, x: int = None, y: int = None, jmp: int = None, thrw: int = None, pckp: int = None):
        #can override specified controller inputs
        #x and y can be ints from -1 to 1 and the rest are bools
        #also unfinished btw
        #an input of 0 for the player parameter would control player 1 and so on
        if x == None:
            x = 2
        if y == None:
            y = 2
        if x in (-1,0,1,2):
            if y in (-1,0,1,2):
                    if jmp == None:
                        jmp = 2
                    if thrw == None:
                        thrw = 2
                    if pckp == None:
                        pckp = 2
                    #the id is so the python script can read data from specific commands and also so u can tell what command caused what to fail.
                    #havent made any read commands tho
                    self.msg_id += 1
                    data = {"message_id":self.msg_id,"com":"set_p_inp","player":player,"x":x,"y":y,"jmp":jmp,"thrw":thrw,"pckp":pckp}
                    self.handle_msg(data)


            else:
                raise ValueError("y exceeded the valid range of -1 to 1!")
        else:
            if y not in (-1,0,1,2):
                raise ValueError("both x and y exceeded the valid range of -1 to 1!")
            else:
                raise ValueError("x exceeded the valid range of -1 to 1!")
    def get_player_info(self, player: int):
        #if the player doesn't exist it'll return an error. i plan to add a command to check what players exist
        self.msg_id += 1
        data = {"message_id":self.msg_id,"com":"get_p_info","player":player}
        response = self.handle_msg(data)
        del response["message_id"]
        del response["ok"]
        del response["error"]
        return response
    def set_player_info(self, player: int = 0, x1: float = None, y1: float = None, x2: float = None, y2: float = None, x1v: float = None, y1v: float = None, x2v: float = None, y2v: float = None, stun: int = None, dead: bool = None, food: int = None, max_food: int = None, persistent: bool = False):
        #unfinished. I left out inv, stomach, bodymode, anim, and anim_frame because i have a feeling they're significantly more difficult to safely control so i'm leaving them for later.
        self.msg_id += 1
        #one liner monster
        partial = "".join(
            "f" if v is None else "t"
            for v in (x1,y1,x2,y2,x1v,y1v,x2v,y2v,stun,dead,food,max_food)
        )
        data = {"message_id":self.msg_id,"com":"set_p_info","player":player,"x1":x1,"y1":y1,"x2":x2,"y2":y2,"x1v":x1v,"y1v":y1v,"x2v":x2v,"y2v":y2v,"stunned":stun,"dead":dead,"food":food,"max_food":max_food,"persistent":persistent,"partial":partial}
        data = {k: v for k, v in data.items() if v is not None}
        self.handle_msg(data)
    
    def get_player_inp(self, player: int):
        #if the player doesn't exist it'll return an error. i plan to add a command to check what players exist
        self.msg_id += 1
        data = {"message_id":self.msg_id,"com":"get_p_inp","player":player}
        response = self.handle_msg(data)
        del response["message_id"]
        del response["ok"]
        del response["error"]
        return response
    
    def get_lvl(self, lvl: str = ""):
        #if the level doesn't exist it'll return an error. i plan to add a command to check what levels exist. "" fetches the current level.
        self.msg_id += 1
        data = {"message_id":self.msg_id,"com":"get_lvl","level":lvl}
        response = self.handle_msg(data)
        del response["message_id"]
        del response["ok"]
        del response["error"]
        xs = response["width"]
        ys = response["height"]
        self.lvl[response["level"]] = response
        if lvl == "":
            self.current_lvl = response["level"]
        return response

    def get_lvl_objs(self, lvl: str = ""):
            #same input as get_lvl()
            self.msg_id += 1
            data = {"message_id":self.msg_id,"com":"get_room_objs","level":lvl}
            response = self.handle_msg(data)
            del response["message_id"]
            del response["ok"]
            del response["error"]
            self.lvl_objs[response["level"]] = response
            if lvl == "":
                self.current_lvl = response["level"]
            return response
    
    def get_tile(self, x: int, y: int, lvl: str = ""):
        if lvl == "":
            lvl = self.current_lvl
        
        if lvl in self.lvl:
            xs = self.lvl[lvl]["width"]
            ys = self.lvl[lvl]["height"]
            if not 0 <= x < xs:
                raise ValueError(f"tried fetching ({x},{y}) which is outside ({xs}x{ys})")
            elif not 0 <= y < ys:
                raise ValueError(f"tried fetching ({x},{y}) which is outside ({xs}x{ys})")
            tile = self.lvl[lvl]["level_geo"][(xs*y)+x]
            pole = self.lvl[lvl]["level_pole_geo"][(xs*y)+x]
            return [tile,pole]
        else:
            #this can fail too tho.
            lvl = self.get_lvl(lvl)["level"]
            return self.get_tile(x,y,lvl)
    def get_obj_info(self, id: int, lvl: str = ""):
        if lvl == "":
            lvl = self.current_lvl
        if id in self.lvl_objs[lvl]["id"]:
            pos = self.lvl_objs[lvl]["id"].index(id)
            return [self.lvl_objs[lvl]["x"][pos],self.lvl_objs[lvl]["y"][pos],self.lvl_objs[lvl]["xv"][pos],self.lvl_objs[lvl]["yv"][pos],self.lvl_objs[lvl]["type"][pos]]
        else:
            raise ValueError(f"({lvl}) doesn't contain ({id})")
    def get_obj_type(self, type: str, lvl: str = ""):
        #returns the ids of every object that falls under that type in the specified room
        if lvl == "":
            lvl = self.current_lvl
        if type in self.lvl_objs[lvl]["type"]:
            items = [i for i, x in enumerate(self.lvl_objs[lvl]["type"]) if x == type]
            ids = []
            for x in range(len(items)):
                ids.append(self.lvl_objs[lvl]["id"][items[x]])
            return ids
        else:
            raise ValueError(f"({lvl}) doesn't contain any ({type})/s")
        
if __name__ == "__main__":
    with rw_api(8888) as api:
        print("started")
        dir = 1
        #the example tps the slugcat 1 tile in whatever direction you try moving using wasd.
        while True:
            try:
                api.get_lvl_objs()
                fruit_id = api.get_obj_type("DangleFruit")[0]
                px = api.get_player_info(0)["x2"]
                ox = api.get_obj_info(fruit_id)[0]
                if abs(ox - px) > 15:
                    if px < ox:
                        dir = 1
                    else:
                        dir = -1
                    api.set_p_inp(0,dir)
            except(ConnectionAbortedError):
                print("RW_API server aborted")
                break
            except(ConnectionError):
                print("RW_API server closed")
                break
        print("Example finished/stoppped")
