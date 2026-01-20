# StudentMGMT - School Management System

A comprehensive school management application built with **ASP.NET Core 8 Web API** and **Vanilla JavaScript** frontend.

## Features

### Students Management
- **List Students**: View all registered students.
- **Add Student**: Register new students with Name, Grade, and Fees status.
- **Edit Student**: Update student details.
- **Delete Student**: Remove student records.
- **Fees**: Mark student fees as paid.
- **Grades**: Assign grades to students for specific subjects.

### Subjects Management
- **List Subjects**: View all available subjects with their Max Scores.
- **Add Subject**: Create new subjects with custom Max Scores.
- **Edit Subject**: Modify subject names and max scores.
- **Delete Subject**: Remove subjects (includes cascade delete support).
- **Search**: Search for subjects by name.

## Architecture

- **Backend**: ASP.NET Core 8 Web API
  - Entity Framework Core with SQL Server
  - Layered Architecture (API, BLL, DAL)
  - Repository Pattern
  - Swagger Documentation

- **Frontend**: 
  - Plain HTML/CSS/JS (No framework needed)
  - Hosted statically by the API
  - Fetch API for backend communication

## Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server

### Running the Application

1. **Clone the repository:**
   ```bash
   git clone https://github.com/KhanSayeem/StudentMGMT.git
   ```

2. **Navigate to the project folder:**
   ```bash
   cd StudentMGMT
   ```

3. **Run the API:**
   ```bash
   dotnet run --project SchoolMgmt.Api
   ```

4. **Access the App:**
   Open your browser and navigate to `http://localhost:5027`

   - **Swagger UI**: `http://localhost:5027/swagger`

## Database

The application uses **Entity Framework Core**. On the first run, it will automatically:
1. Create the Database.
2. Seed it with initial sample data (Students and Subjects).

**Note:** If schema changes are made, the `DbInitializer` is currently configured to recreate the database, resetting data to seed values.
