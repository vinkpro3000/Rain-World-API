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
            tile = self.lvl[lvl]["room_geo"][(xs*y)+x]
            pole = self.lvl[lvl]["room_pole_geo"][(xs*y)+x]
            return [tile,pole]
        else:
            #this can fail too tho.
            lvl = self.get_lvl(lvl)["level"]
            return self.get_tile(x,y,lvl)
        
if __name__ == "__main__":
    with rw_api(8888) as api:
        #example use. makes the player walk until they hit a wall and then turn around infinitely.
        print("started")
        dir = 1
        #the example only fetches the lvl once because its built for arena mode.
        print(json.dumps(api.get_lvl()))
        ppt = 20
        while True:
            try:
                player_info = api.get_player_info(0)
                px = player_info["x1"]/ppt
                py = player_info["y1"]/ppt
                if not api.get_tile(round(px)+dir, round(py), api.current_lvl)[0] == 0:
                    dir = 0-dir
                api.set_p_inp(0,dir,2,2,2,2)
                time.sleep(0.02)
            except(ConnectionAbortedError):
                print("RW_API server aborted")
                break
            except(ConnectionError):
                print("RW_API server closed")
                break
        print("Example finished/stoppped")
