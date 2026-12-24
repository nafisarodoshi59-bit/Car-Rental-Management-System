namespace CarRentalManagement.Data;

/// <summary>
/// The same tables, rules, seed data and view that database.sql writes, but written
/// so it can run on a database that is empty or half built: nothing is dropped and
/// demo rows are only added to an empty table. <see cref="Db"/> runs this by itself
/// when SQL Server has no CarRentalDB yet, so a fresh PC works without SSMS.
/// </summary>
internal static class Schema
{
    public const string Sql = """
        IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
        CREATE TABLE dbo.Users
        (
            UserId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
            FullName     NVARCHAR(80)  NOT NULL,
            Email        NVARCHAR(120) NOT NULL,
            Mobile       VARCHAR(20)   NOT NULL,
            PasswordHash VARCHAR(64)   NOT NULL,
            Role         VARCHAR(12)   NOT NULL,
            IsActive     BIT           NOT NULL CONSTRAINT DF_Users_Active DEFAULT (1),
            CreatedAt    DATETIME2     NOT NULL CONSTRAINT DF_Users_Created DEFAULT (SYSDATETIME()),
            CONSTRAINT UQ_Users_Email  UNIQUE (Email),
            CONSTRAINT UQ_Users_Mobile UNIQUE (Mobile),
            CONSTRAINT CK_Users_Role   CHECK (Role IN ('SuperAdmin', 'Admin', 'Customer'))
        );

        IF OBJECT_ID(N'dbo.Cars', N'U') IS NULL
        CREATE TABLE dbo.Cars
        (
            CarId     INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cars PRIMARY KEY,
            PlateNo   VARCHAR(20)   NOT NULL,
            Make      NVARCHAR(40)  NOT NULL,
            Model     NVARCHAR(60)  NOT NULL,
            [Year]    INT           NOT NULL,
            Category  VARCHAR(20)   NOT NULL,
            Seats     TINYINT       NOT NULL,
            DailyRate DECIMAL(10,2) NOT NULL,
            Status    VARCHAR(16)   NOT NULL CONSTRAINT DF_Cars_Status DEFAULT ('Available'),
            OwnerId   INT           NULL,
            CreatedAt DATETIME2     NOT NULL CONSTRAINT DF_Cars_Created DEFAULT (SYSDATETIME()),
            CONSTRAINT UQ_Cars_Plate  UNIQUE (PlateNo),
            CONSTRAINT CK_Cars_Status CHECK (Status IN ('Available', 'On Trip', 'Maintenance')),
            CONSTRAINT CK_Cars_Cat    CHECK (Category IN ('Sedan', 'SUV', 'Hatchback', 'Microbus', 'Luxury')),
            CONSTRAINT CK_Cars_Seats  CHECK (Seats BETWEEN 2 AND 20),
            CONSTRAINT CK_Cars_Rate   CHECK (DailyRate > 0),
            CONSTRAINT CK_Cars_Year   CHECK ([Year] BETWEEN 1990 AND 2100),
            CONSTRAINT FK_Cars_Owner  FOREIGN KEY (OwnerId) REFERENCES dbo.Users (UserId)
        );

        IF OBJECT_ID(N'dbo.Trips', N'U') IS NULL
        CREATE TABLE dbo.Trips
        (
            TripId         INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Trips PRIMARY KEY,
            CustomerId     INT           NOT NULL,
            CarId          INT           NOT NULL,
            DriverName     NVARCHAR(80)  NULL,
            PickupLocation NVARCHAR(120) NOT NULL,
            DropLocation   NVARCHAR(120) NOT NULL,
            StartDate      DATE          NOT NULL,
            EndDate        DATE          NOT NULL,
            TotalAmount    DECIMAL(10,2) NOT NULL,
            Status         VARCHAR(16)   NOT NULL CONSTRAINT DF_Trips_Status DEFAULT ('Requested'),
            ApprovedById   INT           NULL,
            CreatedAt      DATETIME2     NOT NULL CONSTRAINT DF_Trips_Created DEFAULT (SYSDATETIME()),
            CONSTRAINT CK_Trips_Status CHECK (Status IN ('Requested', 'Assigned', 'Ongoing', 'Completed', 'Cancelled', 'Rejected')),
            CONSTRAINT CK_Trips_Dates  CHECK (EndDate >= StartDate),
            CONSTRAINT CK_Trips_Amount CHECK (TotalAmount >= 0),
            CONSTRAINT FK_Trips_Cust   FOREIGN KEY (CustomerId) REFERENCES dbo.Users (UserId),
            CONSTRAINT FK_Trips_Car    FOREIGN KEY (CarId) REFERENCES dbo.Cars (CarId),
            CONSTRAINT FK_Trips_Admin  FOREIGN KEY (ApprovedById) REFERENCES dbo.Users (UserId)
        );

        IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
        CREATE TABLE dbo.Payments
        (
            PaymentId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Payments PRIMARY KEY,
            TripId    INT           NOT NULL,
            Amount    DECIMAL(10,2) NOT NULL,
            Method    VARCHAR(20)   NOT NULL CONSTRAINT DF_Pay_Method DEFAULT ('Cash'),
            Status    VARCHAR(12)   NOT NULL CONSTRAINT DF_Pay_Status DEFAULT ('Pending'),
            PaidOn    DATETIME2     NULL,
            Reference VARCHAR(40)   NULL,
            CONSTRAINT CK_Pay_Method CHECK (Method IN ('Cash', 'bKash', 'Nagad', 'Card')),
            CONSTRAINT CK_Pay_Status CHECK (Status IN ('Pending', 'Paid', 'Refunded')),
            CONSTRAINT CK_Pay_Amount CHECK (Amount > 0),
            CONSTRAINT FK_Pay_Trip   FOREIGN KEY (TripId) REFERENCES dbo.Trips (TripId)
        );

        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Trips_Customer')
            CREATE INDEX IX_Trips_Customer ON dbo.Trips (CustomerId);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Trips_Status')
            CREATE INDEX IX_Trips_Status ON dbo.Trips (Status);
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Payments_Trip')
            CREATE INDEX IX_Payments_Trip ON dbo.Payments (TripId);

        IF OBJECT_ID(N'dbo.vw_TripSummary', N'V') IS NULL
        EXEC(N'
        CREATE VIEW dbo.vw_TripSummary AS
        SELECT  t.TripId,
                t.Status,
                u.FullName                        AS CustomerName,
                u.Mobile                          AS CustomerMobile,
                c.Make + '' '' + c.Model          AS CarName,
                c.PlateNo,
                t.PickupLocation,
                t.DropLocation,
                t.StartDate,
                t.EndDate,
                DATEDIFF(DAY, t.StartDate, t.EndDate) AS Days,
                t.TotalAmount,
                a.FullName                        AS ApprovedBy,
                p.Status                          AS PaymentStatus,
                p.Method                          AS PaymentMethod,
                p.Amount                          AS PaidAmount
        FROM dbo.Trips t
        JOIN dbo.Users u ON u.UserId = t.CustomerId
        JOIN dbo.Cars  c ON c.CarId  = t.CarId
        LEFT JOIN dbo.Users a    ON a.UserId = t.ApprovedById
        LEFT JOIN dbo.Payments p ON p.TripId = t.TripId;');

        /* ---- demo rows: only into empty tables, never on top of real data ----
           every trip belongs to the one demo customer (UserId 4, Nusrat Jahan),
           because a trip whose customer row is missing breaks the foreign key and
           stops the whole build ---- */

        DECLARE @fresh BIT = 0;
        IF NOT EXISTS (SELECT 1 FROM dbo.Users) AND NOT EXISTS (SELECT 1 FROM dbo.Cars)
            SET @fresh = 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.Users)
        INSERT INTO dbo.Users (FullName, Email, Mobile, PasswordHash, Role, IsActive) VALUES
        ('Sajib Ayan',      'sajib@gmail.com',      '01700-000001', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2)), 'SuperAdmin', 1),
        ('Rafiq Hasan',     'rafiq@gmail.com',      '01700-000002', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2)), 'Admin',      1),
        ('Mehedi Karim',    'mehedi@gmail.com',     '01700-000003', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2)), 'Admin',      1),
        ('Nusrat Jahan',    'nusrat@gmail.com',     '01800-000004', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'cust1234'), 2)), 'Customer',   1),
        ('Nafisa Tasnim Rodoshi', 'nafisa@gmail.com', '01700-000008', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2)), 'SuperAdmin', 1);

        IF NOT EXISTS (SELECT 1 FROM dbo.Cars)
        INSERT INTO dbo.Cars (PlateNo, Make, Model, [Year], Category, Seats, DailyRate, Status, OwnerId) VALUES
        ('DHA-GA-11-2233', 'Toyota',    'Corolla Axio',  2021, 'Sedan',    4, 3200, 'Available',   1),
        ('DHA-GA-11-2234', 'Honda',     'Vezel',         2020, 'SUV',      5, 2800, 'Available',   1),
        ('DHA-GA-11-2235', 'Toyota',    'Noah',          2019, 'Microbus', 7, 3100, 'On Trip',     1),
        ('DHA-GA-11-2236', 'Toyota',    'Premio',        2018, 'Sedan',    4, 3500, 'Available',   2),
        ('DHA-GA-11-2237', 'Nissan',    'X-Trail',       2019, 'SUV',      5, 4200, 'On Trip',     2),
        ('DHA-GA-11-2238', 'Suzuki',    'Swift',         2020, 'Hatchback',4, 2200, 'Available',   2),
        ('DHA-GA-11-2239', 'Suzuki',    'Wagon R',       2017, 'Hatchback',4, 2000, 'Available',   3),
        ('DHA-GA-11-2240', 'Toyota',    'Allion',        2016, 'Sedan',    4, 2900, 'Maintenance', 3),
        ('DHA-GA-11-2241', 'Honda',     'City',          2021, 'Sedan',    4, 3000, 'Available',   1),
        ('DHA-GA-11-2242', 'Mitsubishi','Pajero Sport',  2018, 'SUV',      7, 5200, 'On Trip',     1),
        ('DHA-GA-11-2243', 'Toyota',    'Hiace',         2015, 'Microbus', 11,3800, 'Available',   2),
        ('DHA-GA-11-2244', 'Hyundai',   'Creta',         2022, 'SUV',      5, 3900, 'Available',   2),
        ('DHA-GA-11-2245', 'Kia',       'Sportage',      2021, 'SUV',      5, 4100, 'On Trip',     3),
        ('DHA-GA-11-2246', 'Toyota',    'Aqua',          2019, 'Hatchback',4, 2400, 'Available',   1),
        ('DHA-GA-11-2247', 'Honda',     'Grace',         2018, 'Hatchback',4, 2300, 'Available',   2),
        ('DHA-GA-11-2248', 'Toyota',    'Fortuner',      2020, 'SUV',      7, 5600, 'Available',   1),
        ('DHA-GA-11-2249', 'BMW',       '520d',          2017, 'Luxury',   4, 9000, 'Available',   1),
        ('DHA-GA-11-2250', 'Mercedes',  'E250',          2018, 'Luxury',   4, 10500,'Available',   1),
        ('DHA-GA-11-2251', 'Toyota',    'Land Cruiser',  2016, 'Luxury',   7, 12000,'On Trip',     1),
        ('DHA-GA-11-2252', 'Nissan',    'Sunny',         2019, 'Sedan',    4, 2600, 'Available',   3),
        ('DHA-GA-11-2253', 'Mazda',     'Axela',         2017, 'Sedan',    4, 2700, 'Available',   3),
        ('DHA-GA-11-2254', 'Toyota',    'Prius',         2018, 'Hatchback',4, 2900, 'Available',   2),
        ('DHA-GA-11-2255', 'Mitsubishi','Lancer EX',     2016, 'Sedan',    4, 2500, 'Available',   2),
        ('DHA-GA-11-2256', 'Great Wall', 'Hover H5',     2017, 'SUV',      5, 3300, 'Available',   3);

        IF @fresh = 1 AND NOT EXISTS (SELECT 1 FROM dbo.Trips)
        INSERT INTO dbo.Trips (CustomerId, CarId, DriverName, PickupLocation, DropLocation, StartDate, EndDate, TotalAmount, Status, ApprovedById) VALUES
        (4, 3,  'Abdul Karim', 'Dhanmondi',      'Cox''s Bazar',   '2026-12-12', '2026-12-15',  9600, 'Ongoing',   2),
        (4, 2,  'Jashim Uddin','Gulshan',        'Sylhet',         '2026-12-18', '2026-12-20',  5600, 'Assigned',  2),
        (4, 8,  'Rafiq Ali',   'Mirpur',         'Chattogram',     '2026-11-02', '2026-11-06', 11600, 'Completed', 2),
        (4, 5,  'Selim Mia',   'Uttara',         'Bandarban',      '2026-12-20', '2026-12-24', 16800, 'Requested', NULL),
        (4, 1,  'Kamal Hossain','Bashundhara',   'Rajshahi',       '2026-11-20', '2026-11-22',  6400, 'Completed', 3),
        (4, 10, 'Nazmul Islam','Mohakhali',      'Rangamati',      '2026-12-25', '2026-12-29', 20800, 'Requested', NULL),
        (4, 6,  'Habib Rahman','Khilgaon',       'Khulna',         '2026-10-05', '2026-10-07',  4400, 'Completed', 2),
        (4, 13, 'Shafiq Ahmed','Mohammadpur',    'Cox''s Bazar',   '2026-12-08', '2026-12-11', 12300, 'Rejected',  3),
        (4, 19, 'Anwar Hossain','Baridhara',     'Sundarban',      '2026-12-30', '2027-01-03', 48000, 'Requested', NULL),
        (4, 16, 'Mizanur Rahman','Gulshan 2',    'Saint Martin',   '2026-09-14', '2026-09-18', 22400, 'Completed', 1),
        (4, 12, 'Tanvir Alam', 'Badda',          'Sreemangal',     '2026-12-14', '2026-12-16',  7800, 'Ongoing',   3),
        (4, 24, 'Arif Chowdhury','Mirpur DOHS',  'Rangpur',        '2026-08-22', '2026-08-25',  9900, 'Cancelled', 2);

        IF @fresh = 1 AND NOT EXISTS (SELECT 1 FROM dbo.Payments)
        INSERT INTO dbo.Payments (TripId, Amount, Method, Status, PaidOn, Reference) VALUES
        (1,  9600,  'bKash', 'Paid',    '2026-12-11 10:20', 'BKS8F2K91'),
        (2,  5600,  'Card',  'Paid',    '2026-12-15 18:05', 'CRD-771204'),
        (3, 11600,  'Cash',  'Paid',    '2026-11-06 20:30', NULL),
        (4, 16800,  'Nagad', 'Pending', NULL,                NULL),
        (5,  6400,  'bKash', 'Paid',    '2026-11-20 09:15', 'BKS3H7L02'),
        (6, 20800,  'Cash',  'Pending', NULL,                NULL),
        (7,  4400,  'bKash', 'Paid',    '2026-10-05 08:40', 'BKS1M4T55'),
        (9, 48000,  'Card',  'Pending', NULL,                NULL),
        (10,22400,  'bKash', 'Paid',    '2026-09-14 11:10', 'BKS6P2R18'),
        (11, 7800,  'Cash',  'Paid',    '2026-12-14 07:55', NULL),
        (12, 9900,  'bKash', 'Refunded','2026-08-22 16:25', 'BKS9W3Q62');
        """;
}
