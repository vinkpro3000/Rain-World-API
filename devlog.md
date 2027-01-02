# RW API devlog!

## Intro

Hi! RW API is an api for the game that lets external programs on your pc fetch and send data to the game over a TCP port.
I'm developing this api so that my future RW projects(foreshadowing Machine World) can all control the game without giving me a headache. I'm learning how git, github, and C# work from essentially scratch so development may be slow but I'm hoping by the time I'm done I'll be relatively competent.

## 2026/12/13: first actual commit

**Did**

- Hooked `Player.checkInput` as a first step. slugcat currently always walks right
- Made a `.gitignore`, renamed the project to RainWorldApi

**Learned**

- VERY basic C# syntax
- How to crawl around the game files using DnSpy
- Learned commit authors come from your git config instead of login the hard way

**Problems**

- Pushed with the wrong account, fixed it with `commit --amend` + force push

**Next**

- TCP server in the background

## 2026/12/17: now technically an api

**Did**

- Wrote `rw_api_server` as a really basic start for the server. it still only controls every player's horizontal inputs
- Made a simple example python client to control the mod

**Learned**

- Basics of the threads
- Basics of the socket module in python
- How to use locks in C#

**Problems**

- Server thread would crash when a client program closed. I solved it by making it catch `IOException`s
- Made the server thread catch and log invalid inputs instead of crashing
- the game could fetch the api's data when it was only halfway thru with updating it(not really for a single int but down the line it could). Solved it before it became a problem by adding the `inp_lock` lock

**Next**

- Control all player inputs(for player 1)
- More flexible format for data transfer(maybe Jsons?)

## 2026/12/18: json implementation and proper player control

**Did**

- rewrote `rw_api_server` and `player_input_override` to support jsons using JsonUtility from Unity.
- added support for partial to full player control on any and all specified player(even past vanilla's 4 player limit so I actually beat my goal)
- rewrote `exampleclient` to control players by calling the set_p_inp() function

**Learned**

- Basics of the JsonUtility class
- How to use dunder methods for the python client
- How to use Dictionaries in C#

**Problems**

- C# side would translate "None" from python into 0 forcing 100% player control instead of allowing for partial control. Solved it by making the client convert None to 2 and having `player_input_override` auto convert the right inputs back to bools
- Made the server thread catch and log invalid json inputs instead of crashing
- assumed JsonUtility could read nested data. The catcher I put for an empty input helped me find and fix the problem way faster than I would've otherwise.
- forgot to have each message end with a newline(easy fix)

**Next**

- Create a fetch command to grab a specified player's data
- Have the server reply to every command even on success

## 2026/12/19: implemented proper 2 way communication and made the framework for additional commands and command types.

**Did**

- rewrote `rw_api_server` to catch mistakes on the client side and send them back using the planned protocol format Ex: `{"message_id":0,"ok":0,"error":"invalid data"}`
- rewrote `exampleclient` to expect a response from the server and process it using the handle_msg() function.(even neatly handles errors!)
- since handle_msg() returns the response as a dict I basically have the groundwork for "get" commands laid out already
- both `rw_api_server` and `exampleclient` have been restructured to make adding new commands easier in the future.

**Learned**

- How to properly read Jsons in python
- How to make/format Jsons in C#
- How to make custom exception types in python
- To use StreamWriter to make the writing process easier on the server side

**Problems**

- The single switch structure I was using before wouldn't work well once I started adding more command types so I changed it to use several switches that all set values which are finally read and used to build the response Json.
- Similarly restructured `exampleclient` to handle the sending of the message with handle_msg() instead of having to crawl thru and fix every command I add in the future manually.

**Next**

- Create a fetch command to grab a specified player's data(I laid out the groundwork for that here but I didnt actually create it).
- Possibly change `exampleclient` to serve as an importable python module instead of just an example for how to make your own custom client.

## 2026/12/20: quick push before going to bed. actual devlog tmrw

**Did**

- added the get_p_info() to `rw_api_server` and `exampleclient` 

Ex: `{"player": 0, "x1": 508.1931457519531, "y1": 236.75193786621094, "x2": 508.1799621582031, "y2": 219.75193786621094, "x1v": 4.357631683349609, "y1v": -4.641138076782227, "x2v": 4.3427886962890625, "y2v": -12.641130447387695, "stunned": 0, "inventory": ["", ""], "dead": false, "food": 0, "max_food": 5, "stomach": "", "bodymode": "Default", "anim": "None", "anim_frame": 5}` (what a mouthful)

- tweaked `rw_api_server` to support additional command TYPES

**Learned**

- How to properly read Jsons in python
- How to make/format Jsons in C#
- How to make custom exception types in python
- To use StreamWriter to make the writing process easier on the server side

**Problems**

- the work I did to allow multiple commands didnt really apply to multiple command TYPES (get/set) so I tweaked the structure again and added a string named msg_type so the server knows how to handle the response properly.
- Mystery crash when trying to close the game via the exit button. Plan to look into it but i believe its due to the server waiting on the network while everything else is closing.

**Next**

- Create a Fetch command for the players controller inputs.(get_p_inp())
- Create a Fetch command for the current loaded level.(get_lvl())

## 2026/12/21: added get_p_inp()

**Did**

- added the get_p_inp() to `rw_api_server` and `exampleclient` 

Ex: `{"message_id": 1, "ok": 1, "error": "", "player": 0, "x": 0, "y": 0, "jmp": false, "thrw": false, "pckp": false}`

**Learned**

- to use json.dumps to print protocol examples in true json format instead of tweaking it by hand

**Problems**

- Didn't look into the mystery crash since this was a 30 min feature addition doing this tmrw for sure
- The Protocol file isn't in a state where you could make your own client following it. fixing this tmrw

**Next**

- Fix the mystery crash
- Create a Fetch command for the current loaded level.(get_lvl())

## 2026/12/22: fixed the crash

**Did**

- Made the protocol file include examples for what the client should send.
- moved some variables from inside `rw_api_server` to the whole class so `OnApplicationQuit` can help the server close properly.
- Made `exampleclient` log when the server closes naturally instead of throwing an error and crashing.

**Learned**

- to make variables volatile to allow multiple threads to use them properly.
- how to use `OnApplicationQuit` instead of just hoping for the best.
- how to use ? when closing things in order to prevent errors

**Problems**

- the server thread kept calling JsonUtility while Unity was shutting down but since its a part of Unity when the thread called it JsonUtility didn't exist anymore and it caused a crash.
fixed it by moving client and server outside `rw_api_server` and made the loop while (running) instead of while (true) so `OnApplicationQuit` can set the bool to false and close everything for a proper server shutdown (all before server.Join() to make sure the thread itself closes before unity).

**Next**

- Create a Fetch command for the current loaded level.(get_lvl())

## 2026/12/23: created get_lvl() and get_tile()

**Did**
- Created a dict that stores the level geo of levels the player has entered. (`level`)
- Added get_lvl() to `rw_api_server` and `exampleclient` so the client can access these stored levels.
- Added get_tile() to `exampleclient` so the client can easily read level geometry. (only exists on the client so i didn't cover it in the protocol file)

**Learned**

- How to store 2d arrays as a flat list by storing width and height seperately and calculating the actual posistion using (xs*y)+x (i've been dealing with this problem in scratch for a very long time so this came naturally)
- Tiles don't really store the orientation of slopes so i had to manually check every case.
- You can have a method call itself in python aslong as you stop it before it gets out of control
- Player positions are measured in pixels NOT tiles(should have seen this coming honestly)

**Problems**

- JsonUtility can't deal with nonflat arrays. Solved this by having the geo arrays be flat and sending the level height and width with the response (this is the reason why get_tile exists)
- current_lvl was being set before the lock so if you got really unlucky you could fetch the info while it was out of sync and cause a very confusing crash. Solved it by wrapping the lock around it.
- self.room is null inside pipes so i had it only update current_lvl when it has an actual value.
- the range check for get_tile() was using <= instead of < because i forgot that the level starts at 0,0. Solved it by using < instead.

**Next**

- Make the names more cohesive?(the key name is "level" but when referring to the geometry arrays its "room_geo" and "room_pole_geo" which annoys me now)
- Add more functionality to existing commands (get_player_info mostly)
- Create a command to get item data(like spears on the ground for example)

## 2026/12/26: jolly season is over. new item branch

**Did**
- Created the item branch.
- Created a dict that stores the objs in a level. (`room_objs`)
- Added a new `room.update()` hook to handle object commands
- Added the `get_obj_info` and `get_obj_type` commands (though they only exist on the example client)

**Learned**

- How to make one liners using the if ? then : else.
- How to use the enumerate() function in python.

**Problems**

-Items that don't have a case written for them will immediately fail once I start making the code more complex. Am looking into reflection as a potential solution for a slower all in one case but nothing is guaranteed since the priority is to get Machine World up and running.

**Next**

- Finish up the get commands for players and objects
- Client tick update control over the game to make sure the model doesn't get bad data or respond late because of factors outside its control.
- Update the protocol once this branch's purpose is near completion.

**Thoughts**

- I made the branch so that I could push untested code to the cloud since I wanted to be able to develop this mod on my macbook so the amount of work done in this branch essentially depends on how much time I spend from my main pc.

- I want to be able to have the object and future creature commands be able to automatically deal with variables unique to specific object/creature types so I can avoid making massive switches for every type. Problem is my skill level isn't high enough yet AND I'm pretty sure having this all work dynamically would be very slow which would really hinder the game's max speed when I train networks to play the game (Machine World's goal btw).

- I think I will problably end up using a switch for common items and having it deal with items that I haven't made a case for by just having the switch default capable of handling things its never seen before(would dream of modded items aswell but we will see)

- exampleclient.py is growing quite big and I'm considering just making it an importable python library so anyone can use it easily. I've been told Python has good AI focused libraries but to be honest I haven't taken a look at them. If i decide to make Machine World primarily use python this will become a must.

- I feel I need to focus more on commands that would benefit the AI side of things like manual tick advancements, room controls, game controls, etc

## 2026/12/31: Last Entry of 2026! Added set_player_info command.

**Did**
- Created the `set_player_info` along with the `p_d_overrides`.

**Learned**

- More oneliner techniques

**Problems**

- The protocol file gets even more out of date with every push to this branch. I WILL tidy everything up once I decide that its time to merge.

**Thoughts**

- If you've actually been reading each individual devlog and checking the project files im sure you have noticed that the frequency AND quality of every push has degraded a bit. I'd say its the holiday season thats making it difficult for me to stay consistent. Infact im actually working on RW_API via my managed macbook (i can't emulate Rain World on this which caused me to create this branch so i can feel good about pushing unfinished code). Im not too sure how I will handle updates once school starts since i want to be able to work on this while away from my main PC but im sure I'll figure it out.

- While the API isn't in a state where I'd feel ok releasing it as a standalone mod it is approaching the point where it could be used for a primitive machine learning experiment. All its missing is GAME control(like map,rng,spawns,etc), tick control, and a procedural level creation system(doesn't really concern RW_API)

**Next**

- Adding some quality of life commands and making exampleclient an importable library.
- Adding game control commands

## 2027/1/1: First entry of 2027! Turned exampleclient.py into an importable package.

**Did**

- Split most of `exampleclient` into an importable python package named `RW API`

- Added the `tp_player` command (it just calls `set_player_info` and overrides the player's coords)


**Thoughts**

- I need to get manual game tick advancements via client commands alongside a fetch command for the room settings and game state set commands working before I even begin work on Machine World

- I toyed around with the idea of updating partial persistent player data overrides but it isn't really worth implementing in my opinion.
I have commented it out for now but will most likely erase what i wrote before merging with the main branch.

- As we reach the end of winter break I think I will slow down development of this project. It will still recieve regular updates but they will be weekly compared to my current schedule of just working on this whenever i get the opportunity.