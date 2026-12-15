# DeadlockSoundRecorder

Deadlock Sound Recorder is an application to record, edit and install custom soundpacks for Valves's game Deadlock.

<img width="1005" height="589" alt="image" src="https://github.com/user-attachments/assets/8ff66d7d-8786-4441-8cb8-69244a487352" />

## Table of contents

* [Features](#features)
* [Installation](#installation)
* [Usage](#usage)
* [Troubleshooting](#troubleshooting)
* [Disclaimer](#disclaimer)

## Features

* Record new sounds directly or choose an audio file
* Manage multiple soundpacks
* Apply soundeffects
* Audio trimming
* Install VPK files
* Files are stored on your computer
* New game audio files can be updated directly after patches

## Installation

1. Download the [latest release](https://github.com/vincentfodor/DeadlockSoundRecorder/releases)
2. Download the [Community Source Development Kit](https://deadlockmodding.pages.dev/modding-tools/csdk-12) and put it into the root directory of the application
3. Your root directory should look something like this now:
   * DeadlockSoundRecorder.exe
   * Reduced_CSDK_12
      * content
      * game
      * GUIMapCompiler
      * ...

## Usage

1. Specify your game folder in the settings
   <img width="988" height="162" alt="image" src="https://github.com/user-attachments/assets/5e659e55-0af2-4ca4-813a-70d3cf119f0c" />
2. Decompile sources
3. Create a new sound pack
4. Record sounds or choose audio files
5. Install VPK
6. (Patch your gameinfo.gi in the settings if you haven't done it already for example through a mod manager)

## Troubleshooting

### Games audio files not showing or outdated
> To load the latest game audio files you'll have to set the games directory in the settings and press "Decompile sources". This will decompile all of Deadlocks sound files in a playable format

### Soundpacks are not showing
> Soundpack files are saved in the [Community Source Development Kit](https://deadlockmodding.pages.dev/modding-tools/csdk-12), make sure it is located correctly in the application root directory and the paths are set in the settings

### Issues while installing VPK file
> VPK files are created through VPKEdit, make sure the path to it is set correctly in the settings

### Microphone is not working
> Select your microphone input device in the settings

### Application is not starting
> Starting issues could be due to anti virus software blocking the applications auto-updater. Delete DeadlockSoundRecorderUpdater.exe and try running the application again. Note that this will keep you from receiving updates to the application automatically

### Other issues
> For any other issues please [open an issue](https://github.com/vincentfodor/DeadlockSoundRecorder/issues/new) on GitHub

## Disclaimer
This project is not affiliated with Valve or Deadlock. Any suspensions or bans resulting from modifing the games audio files as well as corruption of game files is not accounted for

## SEO keywords
Deadlock Sound Recorder, Deadlock Audio Recorder, Deadlock Modding Tool, Deadlock Sound Modding, Deadlock Audio Mod, Deadlock Sound Editor, Deadlock Custom Sound Packs, Deadlock Voice Lines, Deadlock Sound Effects, Deadlock Music Replacement, Deadlock VPK Installer, Deadlock VPK Modding, Deadlock Sound Pack Creator, Deadlock Audio Editing, Deadlock Game Audio Files, Deadlock Custom Audio, Deadlock Voice Line Recorder, Deadlock Modding Software, Deadlock Sound Replacement, Deadlock Audio Tools.

