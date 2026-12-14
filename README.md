# 🎬 Movie Seat Booking System

A Movie Seat Booking Web Application developed using **C# and ASP.NET Core 9 MVC** as part of my CDAC PGCP-AC learning journey.

The application allows users to explore available movies, select seats through an interactive seating layout, complete their booking and receive a ticket confirmation.

## 🚀 Features

- Browse available movies with posters and details.
- Filter movies by genre.
- View movie show information and ticket prices.
- Interactive seat selection system.
- Real-time seat availability status.
- Maximum of 6 seats per booking.
- Checkout with customer details.
- Input validation using Data Annotations.
- Automatic booking ID generation.
- Ticket confirmation page.
- Booking history and recent booking activity.
- Prevent duplicate seat bookings.
- JSON-based data persistence.

## 🛠️ Technologies Used

- C#
- ASP.NET Core 9 MVC
- Razor Views
- HTML5
- CSS3
- Bootstrap
- LINQ
- System.Text.Json
- Session Management

## 📚 Concepts Implemented

- MVC Architecture
- Controllers, Models and Views
- ViewModels
- Partial Views
- LINQ Queries
- Extension Methods
- Delegates and Events
- Custom Exception Handling
- JSON Serialization and Deserialization
- Session and TempData
- Dependency Injection
- Data Annotations and Model Validation
- File Handling

## 📂 Project Structure

```text
MovieSeatBookingMVC/
│
├── Controllers/
│   ├── HomeController.cs
│   └── BookingController.cs
│
├── Models/
│   ├── MovieShow.cs
│   ├── Enums.cs
│   └── ViewModels.cs
│
├── Services/
│   └── BookingRepository.cs
│
├── Data/
│   └── shows.json
│
├── Exceptions/
├── Extensions/
│
├── Views/
│   ├── Home/
│   ├── Booking/
│   └── Shared/
│
├── wwwroot/
│   └── images/
│
├── Program.cs
└── MovieSeatBookingMVC.csproj
```

## ⚙️ How to Run

1. Clone this repository.
2. Open the project folder in VS Code or Visual Studio.
3. Make sure .NET 9 SDK is installed.
4. Open the terminal in the project directory.
5. Run the following commands:

```bash
dotnet restore
dotnet run
```

6. Open the localhost URL displayed in the terminal.

## 🎯 Learning Outcomes

This project helped me understand how ASP.NET Core MVC concepts can be used to build a practical booking application.

It also gave me hands-on experience with session management, interactive seat selection, booking validation, custom exceptions and event-driven operations.

---

**Developed as part of my CDAC PGCP-AC journey.**
