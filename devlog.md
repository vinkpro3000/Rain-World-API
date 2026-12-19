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
- Have the sever reply to every command even on success