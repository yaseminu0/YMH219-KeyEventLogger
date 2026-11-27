# Key Event Logger

A simple Windows Forms application developed in **C#** for the **YMH 219 – Object-Oriented Programming (Nesne Tabanlı Programlama)** course at Fırat University.

The application demonstrates how keyboard events can be handled inside a Windows Forms application, displayed with timestamps, and exported to a text file.

## Features

- **Start** – starts recording keyboard events.
- **Stop** – stops recording keyboard events.
- **Clear** – clears the displayed events and the current in-memory log.
- **Save** – exports recorded events to a `.txt` file.
- **Timestamped entries** – each recorded key is stored with the time it was pressed.
- **Status display** – shows whether recording is active or stopped.

## Important scope and privacy note

This project records keyboard events **only while its own application window is active**. It does not run as a system-wide keyboard monitor and does not capture input from other applications. Use the application only for your own testing and learning.

## Technologies

- C#
- .NET 10 (Windows)
- Windows Forms
- Visual Studio 2026

## Requirements

- Windows
- Visual Studio 2026 (or a compatible Visual Studio version)
- .NET 10 SDK with Windows Forms support

## How to run

1. Clone the repository:

   ```bash
   git clone https://github.com/yaseminu0/YMH219-KeyEventLogger.git
   ```

2. Open the project folder.
3. Open **YMH219_KeyEventLogger.slnx** in Visual Studio.
4. Wait for the project to load and restore its dependencies.
5. Run the application using **F5** or **Start** in Visual Studio.

## How to use

1. Run the application.
2. Click **Start** to begin recording key presses while the application window is active.
3. Type in the application's practice area.
4. View the recorded key names and timestamps in the log list.
5. Click **Stop** to stop recording.
6. Click **Save** to choose a location and export the log as a text file.
7. Click **Clear** to remove the current log entries.

## Project structure

```text
YMH219-KeyEventLogger/
├── YMH219_KeyEventLogger.slnx
├── .gitignore
└── YMH219_KeyEventLogger/
    ├── Form1.cs
    ├── Form1.Designer.cs
    ├── Form1.resx
    ├── Program.cs
    ├── Models/
    │   └── KeyLog.cs
    ├── Services/
    │   └── KeyLoggerService.cs
    └── Properties/
```

### Main components

- **Form1.cs** – handles the user interface and keyboard events.
- **Models/KeyLog.cs** – represents a recorded key and its timestamp.
- **Services/KeyLoggerService.cs** – manages the recording state, stores entries, clears logs, and saves them to a text file.

## Learning objectives

This project practices fundamental object-oriented programming and Windows Forms concepts, including:

- Event handling
- Classes and objects
- Separation of responsibilities
- Working with collections
- File input/output
- Windows Forms controls and dialogs

## Author

Developed as a university course assignment for **YMH 219 – Nesne Tabanlı Programlama**.
