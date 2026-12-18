# StudentInfoSystem

A Windows Forms desktop app for managing student records, built with C# and .NET 9.

## Features

- Login with hashed and salted passwords
- Student records management
- User management with roles
- Audit log of user actions
- QR code generation for records

## Requirements

- Windows (x64)
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Microsoft Access Database Engine 2016 Redistributable (x64)

## Getting started

1. Open `StudentInfoSystem.sln` in Visual Studio, or run `dotnet run` in the project folder.
2. On first launch the app creates its Access database at `Database/StudentInfoSystem.accdb` next to the executable.
3. Sign in with the default Super Admin account (`admin` / `admin123`), then change its password.
