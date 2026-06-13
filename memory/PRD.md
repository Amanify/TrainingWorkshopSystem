# PRD — Training Workshop Registration System

## Original problem statement
Build a small C# WinForms system (Visual Studio 2025, SQL Server Express LocalDB)
that lets a training provider manage **learners**, **workshop sessions**, and
**enrolments**, preventing enrolment when a session is full. Must demonstrate OO
features (inheritance/interfaces, relationships, generic lists, event-driven
methods), validation, exception handling, and at least full CRUD on the main
entity/workflow.

## Architecture
- **Language / Framework**: C# 12 on .NET 8 (Windows Forms)
- **IDE**: Visual Studio 2025
- **Database**: SQL Server Express LocalDB — DB and schema auto-created on first run via `Database/CreateDatabase.sql`
- **Layers**:
  - `Models/` — POCOs with validation (`Person` abstract → `Learner`, `Workshop`, `WorkshopSession`, `Enrolment`)
  - `Data/` — `IRepository<T>` interface + ADO.NET repositories using `Microsoft.Data.SqlClient`
  - `Forms/` — `MainForm` (dashboard) + `LearnerForm`, `WorkshopForm`, `SessionForm`, `EnrolmentForm`

## Personas
- **Workshop coordinator** — adds learners, creates sessions, manages enrolments
- **Reception / admin** — quickly enrols walk-ins, checks who is in a session

## Core requirements (static)
1. CRUD on learners
2. CRUD on workshops + sessions (capacity)
3. Enrol learner in session
4. Block enrolment when session full
5. Prevent enrolling same learner twice in same session
6. Validation + friendly error messages
7. Local database with no hard-coded paths

## What's been implemented (Jan 2026)
- Solution + project (`.sln`, `.csproj` for .NET 8 Windows Forms)
- Database initializer that creates `TrainingWorkshopDB` on first start
- Idempotent schema script + seed data for 5 workshops
- Full CRUD on Learner, Workshop, Session
- Enrolment create / view / cancel with **transactional** capacity + duplicate check
- Dashboard with live counts
- Inheritance (`Person`→`Learner`) and `IRepository<T>` interface
- Input validation (required fields, email format, capacity > 0, DOB ≤ today, capacity ≥ current enrolled)
- Friendly handling of SQL UNIQUE violations (duplicate email, duplicate enrolment)
- README with setup, structure, troubleshooting

## Backlog / future enhancements
- P1: Export enrolment list per session to CSV/PDF
- P2: Optional `FeeRecord` entity + simple payment status
- P2: Search/filter boxes on each grid
- P2: Waitlist when session is full
- P3: Trainer entity (currently a free-text field on session)

## Notes for the lecturer
- Project is portable: no absolute paths, uses LocalDB shared instance
- `CreateDatabase.sql` is copied to the output folder via the `.csproj`
- ZIP available at `/app/TrainingWorkshopSystem.zip`
