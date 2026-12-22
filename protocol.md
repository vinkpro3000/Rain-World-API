## Notes:
jsonutility requires the json to be flat so you can't nest data

server connects to and listens to 127.0.0.1 on port 8888

end every message with `\n`(a newline)

I write 7 alot for the message_id examples. its a placeholder. message_id is an int that the server sends back unchanged so the client can be sure its reading the right response.
## Protocol example:

the client sends:
`{"message_id":7,"com":(command name),etc(everything after this is command specific)}`

if its successful the server returns:

`{"message_id":7,"ok":1,"error":""}`

if it fails the server returns:

`{"message_id":7,"ok":0,"error":(the error obv)}`

if your client ever gets a message_id of 0 that means the server didn't set the message_id to what it should've been indicating an error pretty early on.

## Existing commands:

### set_p_inp(player,message_id,x,y,jmp,thrw,pckp)

the player parameter really targets the player above it (Ex: feeding it 0 would control player 1 ingame)

x and y have to be ints ranging from -1 to 1
jmp,thrw, and pckp have to be ints ranging from 0 to 1.(the C# server auto converts them to bools)

a value of 2 for any parameter(minus player ofc) tells the server not to override that specific player input(so technically the valid int range extends to 2)

C# auto converts an empty field to a 0 so your client must manually send 2 for every field for partial control

every command should have a message_id field so you can tell what went thru successfully and what failed

Example: (on running set_p_inp(0,2,2,2,2,2) thru the exampleclient)

client sends:
`{"message_id": 1, "com": "set_p_inp", "player": 0, "x": 2, "y": 2, "jmp": 2, "thrw": 2, "pckp": 2}`

server replies:
`{"message_id": 1,"ok":1,"error":""}`

### get_p_info(player)

x1,y1 are floats that represent the position of the player's upper body chunk.

x2,y2 are floats that represent the position of the player's lower body chunk.

all 4 floats with v added represent the velocity of the player's body chunks following the same name scheme.

stunned is an int that represents whether the player is stunned and for how long(all in one int).

inventory is an array containing everything in the players hands. (expands in the theoretical event that the player has more than 2 things in their hands). "" means that slot is empty.

dead is a bool representing whether the player is dead or not.

food is an int that represents the amount of food the player has eaten.

max_food is an int that represents the total amount of food they can eat before being full.

stomach is a string that represents the item currently in the players stomach. "" means its empty.

bodymode is a string that represents the mode the player's body is in(like crawling or climbing).

anim is a string that represents the players current animation.

anim_frame is an int represents how many frames the player is into the animation they are currently playing.

Ex: (on running get_p_info(0) thru the exampleclient)

client sends:
`{"message_id": 1, "com": "get_p_info", "player": 0}`

server replies:
`{"message_id": 1, "ok": 1, "error": "","player": 0, "x1": 508.1931457519531, "y1": 236.75193786621094, "x2": 508.1799621582031, "y2": 219.75193786621094, "x1v": 4.357631683349609, "y1v": -4.641138076782227, "x2v": 4.3427886962890625, "y2v": -12.641130447387695, "stunned": 0, "inventory": ["", ""], "dead": false, "food": 0, "max_food": 5, "stomach": "", "bodymode": "Default", "anim": "None", "anim_frame": 5}`

### get_p_inp(player)

gives the player's real input(runs before set_p_inp)

unlike the set_p_inp command since there is no "dont override" mode the ints x and y can only range from -1 to 1 and anything else the command returns is a bool

return Ex: (on running get_p_inp(0) thru the exampleclient)

client sends:
`{"message_id": 1, "com": "get_p_inp", "player": 0}`

server replies:
`{"message_id": 1, "ok": 1, "error": "", "player": 0, "x": 0, "y": 0, "jmp": false, "thrw": false, "pckp": false}`
