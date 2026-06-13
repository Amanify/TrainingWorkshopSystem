-- =============================================
-- Training Workshop Registration System
-- Database schema for SQL Server Express LocalDB
-- This script is idempotent: it can be run safely
-- multiple times.
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Learners')
BEGIN
    CREATE TABLE Learners (
        LearnerId      INT IDENTITY(1,1) PRIMARY KEY,
        FirstName      NVARCHAR(60)  NOT NULL,
        LastName       NVARCHAR(60)  NOT NULL,
        Email          NVARCHAR(120) NOT NULL UNIQUE,
        Phone          NVARCHAR(30)  NULL,
        DateOfBirth    DATE          NULL,
        CreatedAt      DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Workshops')
BEGIN
    CREATE TABLE Workshops (
        WorkshopId     INT IDENTITY(1,1) PRIMARY KEY,
        Title          NVARCHAR(120) NOT NULL,
        Description    NVARCHAR(500) NULL,
        Category       NVARCHAR(60)  NULL,
        CreatedAt      DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'WorkshopSessions')
BEGIN
    CREATE TABLE WorkshopSessions (
        SessionId      INT IDENTITY(1,1) PRIMARY KEY,
        WorkshopId     INT           NOT NULL,
        SessionDate    DATETIME2     NOT NULL,
        Location       NVARCHAR(120) NULL,
        Trainer        NVARCHAR(80)  NULL,
        Capacity       INT           NOT NULL CHECK (Capacity > 0),
        CreatedAt      DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_WorkshopSessions_Workshops
            FOREIGN KEY (WorkshopId) REFERENCES Workshops(WorkshopId)
            ON DELETE CASCADE
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Enrolments')
BEGIN
    CREATE TABLE Enrolments (
        EnrolmentId    INT IDENTITY(1,1) PRIMARY KEY,
        LearnerId      INT           NOT NULL,
        SessionId      INT           NOT NULL,
        EnrolledAt     DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        Status         NVARCHAR(20)  NOT NULL DEFAULT 'Confirmed',
        CONSTRAINT FK_Enrolments_Learners
            FOREIGN KEY (LearnerId) REFERENCES Learners(LearnerId)
            ON DELETE CASCADE,
        CONSTRAINT FK_Enrolments_Sessions
            FOREIGN KEY (SessionId) REFERENCES WorkshopSessions(SessionId)
            ON DELETE CASCADE,
        CONSTRAINT UQ_Enrolment_Learner_Session
            UNIQUE (LearnerId, SessionId)
    );
END
GO

-- Seed a couple of workshops so the app is usable out of the box.
IF NOT EXISTS (SELECT 1 FROM Workshops)
BEGIN
    INSERT INTO Workshops (Title, Description, Category) VALUES
        (N'Basic Computer Skills', N'Introduction to using a PC, keyboard, mouse and the internet.', N'Computing'),
        (N'Workplace Communication', N'Improving verbal and written communication in the workplace.', N'Communication'),
        (N'CV Writing', N'How to write an effective CV and cover letter.', N'Career'),
        (N'First Aid Awareness', N'Basic first aid principles for the workplace.', N'Health & Safety'),
        (N'Customer Service Essentials', N'Delivering excellent customer service.', N'Service');
END
GO
