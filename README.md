# Retakes Extension Linker

This repository contains the Native Messaging Host (bridge) required for the [Retakes Rich Presence Chrome/Edge extension](https://github.com/evanhzg/reeeeetakes-chrome) to communicate with your local Discord client.

Because web browsers (like Chrome and Edge) isolate extensions for security, the extension cannot talk directly to your desktop Discord app. This "linker" acts as a bridge between the browser extension and Discord.

## Installation

**Important:** Make sure you have already installed the [Retakes Rich Presence Extension](https://github.com/evanhzg/reeeeetakes-chrome) manually (unpacked) and have your **Extension ID** ready.

1. Download the latest `installer.zip` from the [Releases page](../../releases/latest).
2. Extract the ZIP folder somewhere permanent on your computer (e.g., in your Documents or a dedicated folder). **Do not move this folder after installation**, as the browser will look for the file exactly where it was installed.
3. Open the extracted folder and double-click `install.bat`.
4. A command prompt will appear. It will compile the native host and ask for your **Extension ID**.
5. Paste your Extension ID and press Enter. (You can find your Extension ID on the `chrome://extensions` or `edge://extensions` page).
6. Success! You can now use the Discord RPC feature on retakes.fr.

## How it works

- `Program.cs`: The source code for the native messaging host that forwards messages to Discord RPC.
- `install.bat`: A script that automatically compiles the host, generates the manifest file (`fr.retakes.rpc.json`) with your specific Extension ID, and registers the path in the Windows Registry so your browser can find it.
