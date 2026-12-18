import socket
import random
rw = socket.socket(socket.AF_INET, socket.SOCK_STREAM)

with rw as s:
    s.connect(("127.0.0.1", 8888))
    while True:
        print("send:")
        s.sendall((input() + "\n").encode())
