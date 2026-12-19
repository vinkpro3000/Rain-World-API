## Notes:
jsonutility requires the json to be flat so you can't nest data

server connects to 127.0.0.1 on port 8888

end every message with `\n`(a newline)

## Protocol example:
the client sends:

{"message_id":7,"com":(command name),etc(everything after this is command specific)}

if its successful it doesnt return anything.

if it fails the server returns:

{"message_id":7,"ok":0,"error":(the error obv)}

None of the error/success messages have been implemented yet. This is the current future goal

## Existing commands:

### set_p_inp(player,message_id,x,y,jmp,thrw,pckp)

the player parameter really targets the player above it (Ex: feeding it 0 would control player 1 ingame)

x and y have to be ints ranging from -1 to 1
jmp,thrw, and pckp have to be ints ranging from 0 to 1.(the C# server auto converts them to bools)

a value of 2 for any parameter(minus player ofc) tells the server not to override that specific player input(so technically the valid int range extends to 2)

C# auto converts an empty field to a 0 so your client must manually send 2 for every field for partial control

every command should have a message_id field so you can tell what went thru successfully and what failed

Example msg:
`{"message_id": 1, "com": "set_p_inp", "player": 0, "x": 1, "y": 0, "jmp": 1, "thrw": 1, "pckp": 1}`
