# dcit318-assignment2-22224572

DCIT 318 — Assignment 2: Object-Oriented Programming in C# (Student ID: 22224572)

Three console applications demonstrating different OOP principles:

| Folder | Concept |
|---|---|
| `InheritanceApp` | Inheritance and method overriding (`Animal` → `Dog` / `Cat`) |
| `AbstractClassApp` | Abstract classes and methods (`Shape` → `Circle` / `Rectangle`) |
| `InterfaceApp` | Interfaces (`IMovable` → `Car` / `Bicycle`) |

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

## How to run

From this repository's root folder:

```bash
dotnet run --project InheritanceApp
dotnet run --project AbstractClassApp
dotnet run --project InterfaceApp
```

## Expected output

**InheritanceApp**
```
Some generic sound
Bark
Meow
```

**AbstractClassApp**
```
Circle area (radius = 5): 78.54
Rectangle area (4 x 6): 24.00
```

**InterfaceApp**
```
Car is moving
Bicycle is moving
```
