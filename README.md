# UCLM Student Information Management System
University of Cebu Lapu-Lapu and Mandaue – College of Engineering
(BSCpE, BSECE, BSEE, BSIE, BSME)

C# Fundamentals – Final Programming Project
C# Windows Forms + Microsoft SQL Server + ADO.NET

## Features
- Login (default account: **admin / admin123**), max 3 attempts, logout
- Dashboard: total students, enrolled, not enrolled, number of courses, students per course and year level
- Student registration with personal info (name, gender, birthdate, contact, email, address)
- Enrollment info: course, year level, section, school year, semester, status
- Update, delete, view profile
- Search by student number or name, filter by course and year level
- Course / academic program management (add, update, delete)
- Student reports: master list, enrolled students, by course and year, summary per course, gender summary
- Export report to CSV (opens in Excel) and print preview

## What you need
- Visual Studio **2015, 2017, 2019 or 2022** (Community is OK) with the **.NET desktop development** workload
- .NET Framework 4.7.2 (if Visual Studio asks to retarget the project, just choose the version you have and click OK)
- SQL Server Express (or LocalDB) + SQL Server Management Studio (SSMS)

## How to run
1. Open **SSMS**, connect to your server, open `Database/StudentDB.sql` and click **Execute**.
   This creates the `StudentDB` database, the tables, and sample data.
2. Open `StudentInfoSystem.sln` in Visual Studio.
3. Open `Data/DBHelper.cs` and check the connection string. Change `.\SQLEXPRESS` to your server name
   (it is the "Server name" you see when you connect in SSMS).
   - SQL Express: `Data Source=.\SQLEXPRESS;...`
   - LocalDB: `Data Source=(localdb)\MSSQLLocalDB;...`
4. Press **F5** to run. Login with `admin` / `admin123`.

## Project structure
```
StudentInfoSystem/
  Program.cs            starts the app (Login -> Main)
  Data/
    DBHelper.cs         connection string + GetData, Execute, GetValue
    UserData.cs         login query
    CourseData.cs       course queries (add, update, delete, list)
    StudentData.cs      student queries (search, add, update, delete, counts)
    ReportData.cs       report queries
  Models/
    Student.cs          Student class
    Course.cs           Course class
  Helpers/
    Msg.cs              short MessageBox methods
  Forms/
    LoginForm           login screen
    MainForm            dashboard and menu
    StudentForm         student registration and records
    CourseForm          courses / programs
    ReportForm          reports, export to CSV, print
Database/
  StudentDB.sql         database script
```
Forms only handle the screen (buttons, textboxes, tables).
All SQL is inside the Data classes.

## Database tables
- **Users** – login accounts
- **Courses** – CourseID, CourseCode, CourseName, Department
- **Students** – StudentID, StudentNo, FirstName, MiddleName, LastName, Gender, Birthdate, Address, ContactNo, Email, CourseID (FK), YearLevel, Section, SchoolYear, Semester, Status, DateRegistered

## Common errors
- **"Cannot connect to the database"** – wrong server name in `Data/DBHelper.cs`, or SQL Server service is not running.
- **"Cannot open database StudentDB"** – you did not run `StudentDB.sql` yet.
- **"Target framework not installed" when opening** – choose "Change the target to .NET Framework 4.x" (any 4.5 or higher is OK),
  or install the ".NET Framework 4.7.2 targeting pack" from the Visual Studio Installer (Individual components).
