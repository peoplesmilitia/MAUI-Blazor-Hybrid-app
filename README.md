# DeviceCompanion — .NET MAUI Blazor Hybrid App

A cross-platform desktop and mobile application built with .NET MAUI Blazor Hybrid, featuring a decoupled business logic class library, unit tests, and native device API integration via dependency injection.

## Overview
* **Target Platforms:** Windows Desktop & Android Emulator
* **Architecture:** .NET MAUI Blazor Hybrid UI backed by a separate business logic class library and unit test project
* **Native APIs:** `DeviceInfo`, `Battery`, `Preferences`, `Application.UserAppTheme`, and `SecureStorage`

## Project Structure
* **MAUI Blazor Hybrid App:** Cross-platform UI and native platform service registrations
* **Business Logic Class Library:** Decoupled application logic and service abstractions
* **Unit Test Project:** Automated tests verifying core business logic

## Getting Started

### Prerequisites
* Visual Studio with the **.NET Multi-platform App UI development** workload
* Windows 10/11 SDK (for Windows Desktop)
* Android SDK & Emulator (for Android)

### Running the App
1. Clone the repository:
   ```bash
   git clone <repo-url>
   ```
2. Open the solution in Visual Studio.
3. Select **Windows Machine** or an **Android Emulator** as the run target and press **Start**.

### Running Tests
Open **Test Explorer** in Visual Studio (`Test > Test Explorer`, or `Ctrl+E, T`) and select **Run All Tests** (`Ctrl+R, A`).
