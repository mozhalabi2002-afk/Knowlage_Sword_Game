# Knowlage Sword Game

An interactive educational desktop game built with C# Windows Forms and SQL Server. It combines entertainment and knowledge challenges to test players' knowledge and provide an engaging gaming experience.

Game Information

Application Type: Desktop Game

Game Language: English Only

## Features

### Player Features
- Player Registration and Login.
- Difficulty Level Selection.
- Answering General Knowledge Questions.
- Tracking Scores and Game Results.
- Password Management.

### Administration Features
- Add, Edit, and Delete Users.
- Manage Game Questions and Rules.
- View User Activity Logs.
- Manage Player Accounts.

## Technologies Used

- **Programming Language:** C#
- **Desktop Application:** Windows Forms
- **Framework:** .NET Framework 4.7.2
- **Database:** Microsoft SQL Server
- **Data Access:** ADO.NET

## Database

The project includes a SQL database script located at:

`Database/Database.sql`

The script contains:
- Database creation.
- Table creation.
- Initial data insertion.
- Stored Procedures.

## Getting Started

### Prerequisites

- Microsoft SQL Server.
- .NET Framework 4.7.2.

### Database Setup

1. Open SQL Server Management Studio (SSMS).
2. Open the `Database/Database.sql` file.
3. Execute the script to create the database and populate it with the required data.
4. Verify that the database `Knowlage_Sword_Game` has been created successfully.

### Application Configuration

1. Open the `App.config` file.
2. Locate the connection string.
3. Update the SQL Server connection details according to your local environment.
4. Make sure the database name matches `Knowlage_Sword_Game`.

**Note:** Do not publish real database passwords or sensitive credentials in the repository.

### Run the Application

1. Open `Knowlage_Sword_Game.sln` in Visual Studio.
2. Build the solution.
3. Run the application.

## Project Structure

```text
Knowlage_Sword_Game/
│
├── Database/
│   └── Database.sql
│
├── Players/
├── Users/
├── Resources/
├── Properties/
├── clsGlobal/
│
├── App.config
├── Program.cs
├── Knowlage_Sword_Game.csproj
└── Knowlage_Sword_Game.sln
```

## Author

Developed as a C# Windows Forms desktop application.