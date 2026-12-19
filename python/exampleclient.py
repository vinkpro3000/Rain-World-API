import socket
import json
import time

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
                    self.msg_id += 1
                    if jmp == None:
                        jmp = 2
                    if thrw == None:
                        thrw = 2
                    if pckp == None:
                        pckp = 2
                    #the id is so the python script can read data from specific commands and also so u can tell what command caused what to fail.
                    #havent made any read commands tho
                    data = {"message_id":self.msg_id,"com":"set_p_inp","player":player,"x":x,"y":y,"jmp":jmp,"thrw":thrw,"pckp":pckp}
                    self.rw.sendall((json.dumps(data) + "\n").encode())
            else:
                raise ValueError("y exceeded the valid range of -1 to 1!")
        else:
            if y not in (-1,0,1,2):
                raise ValueError("both x and y exceeded the valid range of -1 to 1")
            else:
                raise ValueError("x exceeded the valid range of -1 to 1")
        
if __name__ == "__main__":
    with rw_api(8888) as api:
        #example use
        print("started")
        while True:
            api.set_p_inp(0,1,0,1,1,1)
            api.set_p_inp(1,-1,0,1,1,1)
            time.sleep(1)
            api.set_p_inp(0,-1,0,1,1,1)
            api.set_p_inp(1,1,0,1,1,1)
            time.sleep(1)
            print("looped")
