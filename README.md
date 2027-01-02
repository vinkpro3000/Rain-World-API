# Rain World API

Rain World API is a C# mod intended to let local python programs
observe and control Rain World.

Its initial purpose is to connect the game to Machine World's
Python training system.

## Current status

Early development. An earlier prototype was built with substantial
AI coding assistance(that prototype was never uploaded here). I am rebuilding the project from scratch with no AI generated code.

Check out my [devlog](devlog.md)!

## Initial goals

- Read the player's position and nearby level geometry.
- Send movement and action inputs from Python.
- Reset a simple training scenario.
- Advance gameplay by a controlled number of simulation ticks.
- Report task completion, failure, and elapsed game ticks.

## Scope

The initial API will provide observations, controls, and training
environment operations. Neural network training will live in
[Machine World](https://github.com/vinkpro3000/Machine-world)(check out the repo!).

## Requirements

A local installation of Rain World is required.
The game and its proprietary files are not included.
The importable python package and its example usage require python (tested on 3.15.3)

## Installation

MACOS/Linux:
- python3 -m pip install -e "./RW API"
Windows:
- py -m pip install -e "./RW API"
