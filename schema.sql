-- ============================================================================
-- Rent A Car Rajshahi - Production SQL Server 2022 Relational Database Schema
-- Author: Elite Full-Stack Solution Architect & DB Designer
-- Target DBMS: SQL Server 2022
-- Includes: PK/FK constraints, indexes, Temporal Tables for system audit tracking
-- ============================================================================

CREATE DATABASE RentACarRajshahi;
GO

USE RentACarRajshahi;
GO

-- 1. Customers Table (Handles client registration & credentials)
CREATE TABLE Customers (
    CustomerId INT IDENTITY(1,1) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NOT NULL,
    PhoneNumber NVARCHAR(20) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    NIDNumber NVARCHAR(50) NOT NULL, -- National ID Card
    Address NVARCHAR(250) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL,
    
    CONSTRAINT PK_Customers PRIMARY KEY CLUSTERED (CustomerId),
    CONSTRAINT UQ_Customers_Email UNIQUE (Email),
    CONSTRAINT UQ_Customers_PhoneNumber UNIQUE (PhoneNumber),
    CONSTRAINT UQ_Customers_NID UNIQUE (NIDNumber)
);
GO

-- 2. Drivers Table (Chauffeur management)
CREATE TABLE Drivers (
    DriverId INT IDENTITY(1,1) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(150) NULL,
    PhoneNumber NVARCHAR(20) NOT NULL,
    LicenseNumber NVARCHAR(50) NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Available', -- 'Available', 'Active', 'OffDuty', 'Suspended'
    BaseDailyRate DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL,

    CONSTRAINT PK_Drivers PRIMARY KEY CLUSTERED (DriverId),
    CONSTRAINT UQ_Drivers_PhoneNumber UNIQUE (PhoneNumber),
    CONSTRAINT UQ_Drivers_License UNIQUE (LicenseNumber),
    CONSTRAINT CK_Drivers_Status CHECK (Status IN ('Available', 'Active', 'OffDuty', 'Suspended'))
);
GO

-- 3. Cars Table (Fleet listing with SQL Server 2022 Temporal Table auditing)
-- Preserves historical states of vehicle parameters like rates or availability status.
CREATE TABLE Cars (
    CarId INT IDENTITY(1,1) NOT NULL,
    PlateNumber NVARCHAR(50) NOT NULL,
    Make NVARCHAR(100) NOT NULL,        -- e.g., 'Toyota'
    Model NVARCHAR(100) NOT NULL,       -- e.g., 'Premio', 'Noah', 'Axio', 'X Corolla'
    Year INT NOT NULL,
    SeatingCapacity INT NOT NULL,
    FuelType NVARCHAR(50) NOT NULL,     -- e.g., 'Octane', 'CNG', 'Hybrid', 'Diesel'
    Transmission NVARCHAR(50) NOT NULL DEFAULT 'Automatic',
    Status NVARCHAR(50) NOT NULL DEFAULT 'Available', -- 'Available', 'Booked', 'Maintenance', 'OutOfService'
    BaseDailyRate DECIMAL(18,2) NOT NULL,
    ImageUrl NVARCHAR(500) NULL,
    
    -- Temporal columns
    SysStartTime DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
    SysEndTime DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
    PERIOD FOR SYSTEM_TIME (SysStartTime, SysEndTime),

    CONSTRAINT PK_Cars PRIMARY KEY CLUSTERED (CarId),
    CONSTRAINT UQ_Cars_PlateNumber UNIQUE (PlateNumber),
    CONSTRAINT CK_Cars_Year CHECK (Year >= 2000 AND Year <= YEAR(GETUTCDATE()) + 1),
    CONSTRAINT CK_Cars_Seating CHECK (SeatingCapacity > 0),
    CONSTRAINT CK_Cars_Status CHECK (Status IN ('Available', 'Booked', 'Maintenance', 'OutOfService')),
    CONSTRAINT CK_Cars_BaseDailyRate CHECK (BaseDailyRate > 0)
)
WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = dbo.CarsHistory));
GO

-- 4. PricingRules Table (Dynamic tariff adjustments based on demand seasons/holidays)
CREATE TABLE PricingRules (
    RuleId INT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(150) NOT NULL,
    RateMultiplier DECIMAL(5,2) NOT NULL DEFAULT 1.00, -- e.g., 1.25 for Eid festival peak
    StartDate DATETIME2 NOT NULL,
    EndDate DATETIME2 NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT PK_PricingRules PRIMARY KEY CLUSTERED (RuleId),
    CONSTRAINT CK_PricingRules_Dates CHECK (EndDate > StartDate),
    CONSTRAINT CK_PricingRules_Multiplier CHECK (RateMultiplier > 0)
);
GO

-- 5. Bookings Table (Core rental transactional data, system versioned for historic audits)
CREATE TABLE Bookings (
    BookingId INT IDENTITY(1,1) NOT NULL,
    CustomerId INT NOT NULL,
    CarId INT NOT NULL,
    DriverId INT NULL, -- NULL if self-drive or driver not yet allocated
    PickupDateTime DATETIME2 NOT NULL,
    DropoffDateTime DATETIME2 NOT NULL,
    PickupLocation NVARCHAR(200) NOT NULL,
    DropoffLocation NVARCHAR(200) NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- 'Pending', 'Confirmed', 'Active', 'Completed', 'Cancelled'
    BaseRate DECIMAL(18,2) NOT NULL,    -- Daily rate locked at time of booking
    DriverRate DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    AddonFee DECIMAL(18,2) NOT NULL DEFAULT 0.00,     -- E.g., decorations, extra insurance
    TotalAmount DECIMAL(18,2) NOT NULL,  -- (BaseRate + DriverRate) * Days + AddonFee
    CouponCode NVARCHAR(50) NULL,
    
    -- Temporal columns
    SysStartTime DATETIME2 GENERATED ALWAYS AS ROW START NOT NULL,
    SysEndTime DATETIME2 GENERATED ALWAYS AS ROW END NOT NULL,
    PERIOD FOR SYSTEM_TIME (SysStartTime, SysEndTime),

    CONSTRAINT PK_Bookings PRIMARY KEY CLUSTERED (BookingId),
    CONSTRAINT FK_Bookings_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId),
    CONSTRAINT FK_Bookings_Cars FOREIGN KEY (CarId) REFERENCES Cars(CarId),
    CONSTRAINT FK_Bookings_Drivers FOREIGN KEY (DriverId) REFERENCES Drivers(DriverId),
    CONSTRAINT CK_Bookings_Dates CHECK (DropoffDateTime > PickupDateTime),
    CONSTRAINT CK_Bookings_Status CHECK (Status IN ('Pending', 'Confirmed', 'Active', 'Completed', 'Cancelled')),
    CONSTRAINT CK_Bookings_Amounts CHECK (BaseRate >= 0 AND DriverRate >= 0 AND AddonFee >= 0 AND TotalAmount >= 0)
)
WITH (SYSTEM_VERSIONING = ON (HISTORY_TABLE = dbo.BookingsHistory));
GO

-- 6. Payments Table (Handles transactional receipts for bKash, Nagad, and local cards)
CREATE TABLE Payments (
    PaymentId INT IDENTITY(1,1) NOT NULL,
    BookingId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    PaymentMethod NVARCHAR(50) NOT NULL, -- 'bKash', 'Nagad', 'Card', 'Cash'
    TransactionId NVARCHAR(100) NOT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- 'Pending', 'Completed', 'Failed', 'Refunded'
    PaymentDateTime DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT PK_Payments PRIMARY KEY CLUSTERED (PaymentId),
    CONSTRAINT FK_Payments_Bookings FOREIGN KEY (BookingId) REFERENCES Bookings(BookingId),
    CONSTRAINT UQ_Payments_TransactionId UNIQUE (TransactionId),
    CONSTRAINT CK_Payments_Status CHECK (Status IN ('Pending', 'Completed', 'Failed', 'Refunded')),
    CONSTRAINT CK_Payments_Amount CHECK (Amount > 0)
);
GO

-- 7. MaintenanceLogs Table (Fleet health compliance audits)
CREATE TABLE MaintenanceLogs (
    LogId INT IDENTITY(1,1) NOT NULL,
    CarId INT NOT NULL,
    Description NVARCHAR(500) NOT NULL,
    Cost DECIMAL(18,2) NOT NULL,
    OdometerReading INT NOT NULL,
    ServiceDate DATETIME2 NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

    CONSTRAINT PK_MaintenanceLogs PRIMARY KEY CLUSTERED (LogId),
    CONSTRAINT FK_MaintenanceLogs_Cars FOREIGN KEY (CarId) REFERENCES Cars(CarId),
    CONSTRAINT CK_MaintenanceLogs_Cost CHECK (Cost >= 0),
    CONSTRAINT CK_MaintenanceLogs_Odo CHECK (OdometerReading >= 0)
);
GO

-- ============================================================================
-- Performance Optimization Indices
-- ============================================================================

-- Index to quickly scan for car availability status (reduces lock contention)
CREATE NONCLUSTERED INDEX IX_Cars_Status 
ON Cars(Status) 
INCLUDE (PlateNumber, Model, BaseDailyRate);
GO

-- Filtered Index to prevent booking collisions on available cars
-- Speeds up overlapping reservation checks for active or confirmed trips
CREATE NONCLUSTERED INDEX IX_Bookings_CarId_Dates
ON Bookings(CarId, PickupDateTime, DropoffDateTime)
WHERE Status IN ('Confirmed', 'Active');
GO

-- Index for searching client billing profiles
CREATE NONCLUSTERED INDEX IX_Bookings_CustomerId
ON Bookings(CustomerId, Status);
GO

-- Index for looking up payment transaction status
CREATE NONCLUSTERED INDEX IX_Payments_TransactionId
ON Payments(TransactionId);
GO

-- Index for driver allocation scans
CREATE NONCLUSTERED INDEX IX_Drivers_Status
ON Drivers(Status)
INCLUDE (FullName, PhoneNumber);
GO
