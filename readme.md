# Digital Scoreboard

A football scoreboard app built with .NET MAUI that can be controlled through Bluetooth LE. Great for little league games.

## Features

* LED-style scoreboard display optimized for tablets in landscape
* Bluetooth LE connectivity — host a scoreboard on a tablet and control it from a phone
* Standalone mode for single-device use
* Customizable settings
    * Team Names
    * Game & Play Clock Times
    * Number of Downs (little leagues often have extra downs)
    * Timeouts
    * Default Yards-To-Go
    * Save/Load Rule Sets
* Full screen clock for Half Time or Play Clock
* Referee Card — quick-tap score buttons (+1, +2, +3, +6, -1) for both teams
* Auto-sizing text that fills available space

## Scoreboard Display

* Current quarter/period
* Current Down
* Play Clock
* Game Clock
* Timeouts Remaining
* Ball Possession
* Yards-To-Go
* Team scores

## The Stack

* .NET MAUI
* CommunityToolkit.Mvvm
* Shiny.BluetoothLE & Shiny.BluetoothLE.Hosting
* Shiny.Maui.Shell

## How It Works

The scoreboard screen is designed for tablets in landscape view. It sets up a Bluetooth LE host using Shiny.BluetoothLE.Hosting that allows a second device to connect and control the scoreboard clocks and scores remotely.

You can also control everything by tapping directly on the scoreboard — tap scores, clocks, quarter, down, or yards to change them. The Referee Card expander provides quick-add score buttons for fast game updates.
