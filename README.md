# DeviceCompanion — .NET MAUI Blazor Hybrid App

A cross-platform desktop and mobile application built with .NET MAUI Blazor Hybrid, featuring a decoupled business logic class library, unit tests, and native device API integration via dependency injection.

## Demo

<p align="center">
  <img src="Screenshots/Maui-blazor.gif" alt="DeviceCompanion Demo" width="800" />
</p>

## Screenshots

### Home Page
Overview dashboard displaying live session status, native device telemetry, battery charge ring, and quick navigation.

<p align="center">
  <img src="Screenshots/Screenshot%20of%20home%20page.png" alt="DeviceCompanion Home Page" width="800" />
</p>

### Device Info Page
Displays native hardware and platform details retrieved via .NET MAUI `DeviceInfo` APIs and dependency injection.

<p align="center">
  <img src="Screenshots/Screenshot%20of%20device%20info%20page.png" alt="DeviceCompanion Device Info Page" width="800" />
</p>

### Battery Page
Shows current battery level with a circular charge ring, charging state, power source, and energy saver status.

<p align="center">
  <img src="Screenshots/Screenshot%20of%20battery%20page.png" alt="DeviceCompanion Battery Page" width="800" />
</p>

### Settings Page
Configure dark/light theme preferences, display name, and saved launch details using `Preferences` and CSS variable theming.

<p align="center">
  <img src="Screenshots/Screenshot%20of%20settings%20page.png" alt="DeviceCompanion Settings Page" width="800" />
</p>

### Login
Authenticate with `SecureStorage` to access protected device diagnostics and session status.

<p align="center">
  <img src="Screenshots/login.png" alt="DeviceCompanion Login Page" width="800" />
</p>

## Overview
- **Target Platforms:** Windows Desktop & Android Emulator
- **Architecture:** .NET MAUI Blazor Hybrid UI backed by a separate business logic class library and unit test project
- **Native APIs:** `DeviceInfo`, `Battery`, `Preferences`, and `SecureStorage`

## Project Structure
- **MAUI Blazor Hybrid App:** Cross-platform UI and native platform service registrations
- **Business Logic Class Library:** Decoupled application logic and service abstractions
- **Unit Test Project:** Automated tests verifying core business logic
- **`Screenshots/`:** App preview images, demo GIF, test results, and solution structure used in this README

## Getting Started

### Prerequisites
- Visual Studio with the **.NET Multi-platform App UI development** workload
- Windows 10/11 SDK (for Windows Desktop)
- Android SDK & Emulator (for Android)

### Running the App
1. Clone the repository:
   ```bash
   git clone [https://github.com/peoplesmilitia/MAUI-Blazor-Hybrid-app.git](https://github.com/peoplesmilitia/MAUI-Blazor-Hybrid-app.git)
   ```
2. Open the solution in Visual Studio.
3. Select **Windows Machine** or an **Android Emulator** as the run target and press **Start**.

### Running Tests
Open **Test Explorer** in Visual Studio (`Test > Test Explorer`, or `Ctrl+E, T`) and select **Run All Tests** (`Ctrl+R, A`).