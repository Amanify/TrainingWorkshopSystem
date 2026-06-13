# Training Workshop Registration System

A C# WinForms application that helps a small training provider manage **learners**, **workshop sessions**, and **enrolments**, with capacity enforcement so a full session cannot be over-booked.

> Built for **Microsoft Visual Studio 2025** with **.NET 8 (Windows)** and **SQL Server Express LocalDB**.

---

## 1. Project structure

```
TrainingWorkshopSystem/
├── TrainingWorkshopSystem.sln
└── TrainingWorkshopSystem/
    ├── TrainingWorkshopSystem.csproj
    ├── App.config                       <-- LocalDB connection string
    ├── Program.cs                       <-- Entry point + DB bootstrap
    ├── Database/
    │   └── CreateDatabase.sql           <-- Schema + seed (auto-run on first start)
    ├── Models/
    │   ├── Person.cs                    <-- abstract base class (inheritance)
    │   ├── Learner.cs                   <-- inherits Person
    │   ├── Workshop.cs
    │   ├── WorkshopSession.cs
    │   └── Enrolment.cs
    ├── Data/
    │   ├── IRepository.cs               <-- generic interface (interface usage)
    │   ├── DatabaseHelper.cs            <-- connection + initializer
    │   ├── LearnerRepository.cs
    │   ├── WorkshopRepository.cs
    │   ├── SessionRepository.cs
    │   └── EnrolmentRepository.cs       <-- enforces capacity + duplicate rules
    └── Forms/
        ├── MainForm.cs / .Designer.cs   <-- Dashboard
        ├── LearnerForm.cs / .Designer.cs
        ├── WorkshopForm.cs / .Designer.cs
        ├── SessionForm.cs / .Designer.cs
        └── EnrolmentForm.cs / .Designer.cs
```

## 2. How to open and run

1. Make sure **SQL Server Express LocalDB** is installed.
   It is shipped with Visual Studio 2025 — tick the workload
   *"Data storage and processing"* during VS install, or install standalone from
   <https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb>.
2. Open `TrainingWorkshopSystem.sln` in **Visual Studio 2025**.
3. Press **F5** to build & run.
   On first launch the app will:
   * connect to `(localdb)\MSSQLLocalDB`,
   * create the `TrainingWorkshopDB` database if it does not exist,
   * run `Database/CreateDatabase.sql` to create the four tables and seed a few workshops.

That's it — no manual SQL setup is required.

## 3. Connection string

Lives in `App.config`. The default is:

```
Server=(localdb)\MSSQLLocalDB;Database=TrainingWorkshopDB;Integrated Security=True;TrustServerCertificate=True
```

No absolute file paths are used, so the solution is portable across machines that have LocalDB installed.

## 4. Features

| Area | Operations |
|------|------------|
| **Dashboard** | Live counts of learners, sessions and enrolments |
| **Learners** | Create / Read / Update / Delete + email uniqueness validation |
| **Workshops** | Create / Read / Update / Delete |
| **Sessions** | Create / Read / Update / Delete, capacity field, cannot reduce capacity below current enrolments |
| **Enrolments** | Enrol a learner in a session, **blocks if session is full**, prevents enrolling the same learner twice, cancel enrolment |

### Object-oriented design used

* **Inheritance** — `Learner : Person` (abstract base class with shared validation).
* **Interfaces** — `IRepository<T>` implemented by every repository.
* **Encapsulation** — domain validation lives inside the model `Validate()` methods.
* **Object relationships** — `WorkshopSession` belongs to `Workshop`; `Enrolment` links `Learner` to `WorkshopSession`.
* **Collections / generic lists** — repositories return `List<T>`; forms bind them to `DataGridView`.
* **Event-driven methods** — Button `Click`, `SelectionChanged`, `SelectedIndexChanged` handlers across all forms.

### Input validation & exception handling

* Required fields, email format, future-date check on DOB, positive capacity.
* SQL `UNIQUE` constraints on `Learners.Email` and on `(LearnerId, SessionId)` in `Enrolments`, surfaced to the user as friendly `MessageBox` warnings.
* Capacity check + duplicate check run inside a SQL transaction to avoid race conditions.
* All DB calls are wrapped in `try / catch` and report a user-friendly message rather than crashing.

## 5. Database tables

* `Learners` (LearnerId, FirstName, LastName, Email **UNIQUE**, Phone, DateOfBirth, CreatedAt)
* `Workshops` (WorkshopId, Title, Description, Category, CreatedAt)
* `WorkshopSessions` (SessionId, WorkshopId FK, SessionDate, Location, Trainer, Capacity, CreatedAt)
* `Enrolments` (EnrolmentId, LearnerId FK, SessionId FK, EnrolledAt, Status, **UNIQUE (LearnerId, SessionId)**)

Foreign keys use `ON DELETE CASCADE` so deleting a workshop or learner tidies up its dependent rows.

## 6. Submission notes for the lecturer

* No hard-coded paths — uses LocalDB shared instance.
* The `.sql` schema file is included in the project and is copied to the output folder on build, so it is part of the submitted ZIP.
* The database file (`TrainingWorkshopDB.mdf`) is created automatically by LocalDB the first time the app runs; nothing extra needs to be attached manually.
* If you prefer an attached `.mdf` file in the solution folder instead, change the `App.config` connection string to:
  ```
  Server=(localdb)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\TrainingWorkshopDB.mdf;Integrated Security=True
  ```
  and place a generated `.mdf` file beside the executable.

## 7. Troubleshooting

| Symptom | Fix |
|---------|-----|
| *"A network-related or instance-specific error..."* | LocalDB is not installed. Install it from the link in step 1. |
| *"CreateDatabase.sql was not found"* | In Solution Explorer, select `Database/CreateDatabase.sql`, set **Copy to Output Directory = Copy if newer**. (Already configured in the .csproj.) |
| Want a clean DB | In SSMS or `sqlcmd -S (localdb)\MSSQLLocalDB`, run `DROP DATABASE TrainingWorkshopDB;` and relaunch the app. |
