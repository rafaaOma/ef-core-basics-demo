# EF Core Fundamentals

This repository is a small learning-focused project created to demonstrate a clear understanding of **Entity Framework Core fundamentals**.

The goal of this project is not to build a full application, but to show how EF Core works internally and how it is used correctly in practice.

## What this project demonstrates

- DbContext and DbSet usage
- Database creation using `EnsureCreated`
- Basic CRUD operations
  - Create
  - Read
  - Update
  - Delete
- Change Tracking and entity states
  - Unchanged
  - Modified
  - Detached
- Difference between tracked queries and `AsNoTracking`
- How `SaveChanges()` works with tracked entities
- Simple separation of execution logic for clarity

## Project type

- Minimal API / Console-style execution
- Learning & demonstration purpose
- Not intended to be production-ready

## Technologies used

- .NET 9
- Entity Framework Core 9
- SQL Server

## Why this project exists

This project was built to solidify and demonstrate a real understanding of EF Core basics, including how EF tracks entities and manages changes, rather than relying on templates or advanced abstractions.

It serves as a foundation for using EF Core later in:
- ASP.NET Core Web APIs
- Blazor applications
- Larger backend systems

---

Feel free to explore the code to see how EF Core behaves in different scenarios.
