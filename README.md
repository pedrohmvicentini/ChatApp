# ChatApp
Project ChatApp with .NET 8, MySQL and SignalR

## 📝 Description
ChatApp is a **real-time chat system** built with **.NET 8**, **SignalR**, **EF Core** and **JWT**, following **DDD (Domain-Driven Design)** principles.  
Users can send messages instantly, with all chat history persisted in a relational database.

---

## 🚀 How to Run the Project

### 1. Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)  
- [SQLite](https://www.sqlite.org/download.html) 
- Entity Framework Core CLI

```bash
dotnet tool install --global dotnet-ef

dotnet ef migrations add InitialCreate -s ../WebAPI

dotnet ef database update -s ../WebAPI


