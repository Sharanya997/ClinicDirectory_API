CREATE TABLE tblClinicMst (
    ClinicId      INT IDENTITY(1,1) PRIMARY KEY,
    ClinicCode    NVARCHAR(20)  NOT NULL UNIQUE,
    Name          NVARCHAR(200) NOT NULL,
    ClinicType    NVARCHAR(20)  NOT NULL,   -- GP, Specialist, Dental, Hospital
    Address       NVARCHAR(500) NOT NULL,
    City          NVARCHAR(100) NOT NULL,
    State         NVARCHAR(50)  NOT NULL,
    Postcode      NVARCHAR(5)   NOT NULL,
    Phone         NVARCHAR(20)  NOT NULL,   -- stored normalized: 60XXXXXXXXX
    PanelSince    DATE          NULL,
    RecStatus     CHAR(1)       NOT NULL DEFAULT 'A',  -- A = active, D = deactivated
    CreateUserId  INT           NULL,
    CreateDate    DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
    ModifyUserId  INT           NULL,
    ModifyDate    DATETIME2     NULL
);

CREATE INDEX IX_ClinicMst_State_Type_Status
    ON tblClinicMst(State, ClinicType, RecStatus);

CREATE TABLE tblClinicOperatingHourTxn (
    OperatingHourId INT IDENTITY(1,1) PRIMARY KEY,
    ClinicId        INT      NOT NULL,
    DayOfWeek       TINYINT  NOT NULL,  
    OpenTime        TIME     NULL,
    CloseTime       TIME     NULL,      
    Is24Hours       BIT      NOT NULL DEFAULT 0,
    RecStatus       CHAR(1)  NOT NULL DEFAULT 'A',
    CreateUserId    INT      NULL,
    CreateDate      DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    ModifyUserId    INT      NULL,
    ModifyDate      DATETIME2 NULL,
    CONSTRAINT FK_OperatingHour_Clinic
        FOREIGN KEY (ClinicId) REFERENCES tblClinicMst(ClinicId)
);

CREATE INDEX IX_OperatingHour_ClinicId_Day
    ON tblClinicOperatingHourTxn(ClinicId, DayOfWeek, RecStatus);