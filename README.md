# MVCViewsTest

A practice ASP.NET MVC 5 application that demonstrates routing, controllers, and Razor views on .NET Framework 4.8.

## Overview

The project contains a `HomeController` with views for common application pages:

- Home
- Register
- Login
- Forgot password
- Reset password
- Contact
- Our mission
- About

The application uses the default MVC route:

```text
/{controller}/{action}/{id}
```

When no route values are provided, the application opens `Home/Index`.

## Technology Stack

- C#
- ASP.NET MVC 5.2.9
- ASP.NET Razor 3.2.9
- .NET Framework 4.8
- Visual Studio
- IIS Express for local development

## Project Structure

```text
MVCViewsTest/
├── App_Start/
│   └── RouteConfig.cs          # MVC route configuration
├── Controllers/
│   └── HomeController.cs       # Home page actions
├── Views/
│   ├── Home/                   # Home-related Razor and Web Forms views
│   ├── Shared/                 # Shared views
│   └── Test/                   # Practice views
├── Global.asax                 # ASP.NET application entry point
├── Web.config                  # Application configuration
├── packages.config             # NuGet package references
└── MVCViewsTest.csproj         # Visual Studio project file
```

## Prerequisites

- Windows
- Visual Studio with ASP.NET and web development tools installed
- .NET Framework 4.8 Developer Pack
- IIS Express, included with Visual Studio

## Getting Started

1. Clone the repository:

   ```powershell
   git clone https://github.com/VidyaShankarYadav/MVC-Views-Practice.git
   ```

2. Open `MVCViewsTest.slnx` in Visual Studio.

3. Restore the NuGet packages if Visual Studio does not restore them automatically.

4. Set `MVCViewsTest` as the startup project.

5. Run the application with IIS Express (`F5` or `Ctrl+F5`).

The home page should be available at:

```text
https://localhost:<port>/Home/Index
```

The port is assigned by Visual Studio or IIS Express.

## Available Routes

| Page | URL |
| --- | --- |
| Home | `/Home/Index` |
| Register | `/Home/Register` |
| Login | `/Home/Login` |
| Forgot password | `/Home/ForgotPassword` |
| Reset password | `/Home/ResetPassword` |
| Contact | `/Home/Contact` |
| Our mission | `/Home/OurMission` |
| About | `/Home/About` |

## Notes

This is a view and routing practice project. The forms and navigation pages are intended for learning and demonstration and do not provide production-ready authentication or password-management functionality.

## License

No license has been specified for this project.
