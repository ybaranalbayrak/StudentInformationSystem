# Student Information System

A desktop program for managing students, courses, and course enrollments.
I made it as a school project with C# and Windows Forms. The data is saved in a SQL Server database.

![Students tab](screenshots/students.png)

## What can the program do?

**Students**
- Add, edit, and delete students
- Search by student number or name
- The program checks the phone number and the e-mail address

**Courses**
- Add, edit, and delete courses
- Search by course code or name
- Credits must be a positive whole number

**Enrollment**
- Enroll a student in a course
- Remove an enrollment (the student and the course stay in the database)
- A student cannot enroll in the same course two times

**Reports**
- Student list
- Courses of one student, with the total credits
- Students in one course
- You can save every report as a CSV file and open it in Excel

**Other**
- Press **Enter** to go to the next field
- Dark teal design made with MaterialSkin

## Screenshots

### Courses
![Courses tab](screenshots/courses.png)

### Enrollment
![Enrollment tab](screenshots/enrollment.png)

### Reports
![Reports tab](screenshots/reports.png)

## Technologies

- C#, .NET Framework 4.8, Windows Forms
- SQL Server (Express or LocalDB) with ADO.NET and parameterized queries
- [MaterialSkin.2](https://www.nuget.org/packages/MaterialSkin.2) (NuGet package) for the design

## Database

The database is called `StudentInformationSystem`. It has three tables:

```
Students (1) ----< Enrollments >---- (1) Courses
```

- `Students`: student number, name, department, phone, e-mail
- `Courses`: course code, course name, credits, semester
- `Enrollments`: connects a student to a course. A student can have the same course only once.
  If you delete a student or a course, its enrollments are deleted too.

## How to run

1. Install Visual Studio with the **.NET desktop development** workload.
   LocalDB (a small SQL Server) is installed with it.
2. Create the database. Open `Database.sql` in SQL Server Management Studio
   (or in Visual Studio: *View > SQL Server Object Explorer > New Query*) and run it.
   It creates the database, the tables, and some sample data.
3. Open the `.sln` file in Visual Studio. When you build the project for the first time,
   NuGet downloads MaterialSkin.2 automatically.
4. Check the connection string in `DbHelper.cs`. The default is LocalDB:

   ```
   Server=(localdb)\MSSQLLocalDB;Database=StudentInformationSystem;Integrated Security=True;
   ```

   If you use SQL Server Express, change the server name to `.\SQLEXPRESS`.
   If you are not sure about your server name, run `SELECT @@SERVERNAME;` in SQL Server Management Studio.
5. Press **F5** to start the program.

## Project files

| File | What is inside |
|---|---|
| `Program.cs` | Starts the program |
| `DbHelper.cs` | Connects to the database and runs the queries |
| `Form1.cs` | Main window: theme, table style, startup |
| `Form1.Students.cs` | Students tab |
| `Form1.Courses.cs` | Courses tab |
| `Form1.Enrollments.cs` | Enrollment tab |
| `Form1.Reports.cs` | Reports tab and CSV export |
| `Form1.Keys.cs` | Enter key goes to the next field |
| `Database.sql` | Script that creates the database and sample data |

## AI assistance

I used an AI assistant (Claude, made by Anthropic) while I was making this project.
It helped me plan the steps, write the code, and fix errors.

I decided what the program should do and chose the design and the colors.
I also chose some extra features, for example the phone and e-mail check,
the total credits, and the Enter key. We worked step by step, and I ran and tested
every part of the program myself.

## Notes

- All names and numbers in the sample data are made up.
- The user interface is in English.
