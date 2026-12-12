------------------------------------------------------------------------------------------------
-- 
CREATE TABLE TB_Admin
(
	AdminID INT Primary Key IDENTITY(1,1),
	AdminKeyID UNIQUEIDENTIFIER DEFAULT NEWID() Not Null,
	FullName NVARCHAR(150),	
	MobileNumber NVARCHAR(15) Not Null,
	EmailID NVARCHAR(50),
	Password NVARCHAR(32),
	CreatedByID INT,
	CreatedOnDate DATETIME,
	UpdatedByID INT,
	UpdatedOnDate DATETIME,
	Status BIT
)
GO

--------------------------------------------------------------------------------------------------
-- User
CREATE TABLE TB_User
(
	UserID INT Primary Key IDENTITY(1,1),
	UserKeyID UNIQUEIDENTIFIER DEFAULT NEWID() Not Null,
	FullName NVARCHAR(150),	
	MobileNumber NVARCHAR(15) Not Null,
	EmailID NVARCHAR(50),
	BusinessName NVARCHAR(150),
	BusinessAddress NVARCHAR(300),
	Password NVARCHAR(32),
	CreatedByID INT,
	CreatedOnDate DATETIME,
	UpdatedByID INT,
	UpdatedOnDate DATETIME,
	Status BIT
)
GO

----------------------------------------------------------------------------------------------------

--------------------------------------------------------------------------------------------------
-- Milk Type
CREATE TABLE TB_MilkType
(
	MilkTypeID INT Primary Key IDENTITY(1,1),
	MilkTypeKeyID UNIQUEIDENTIFIER DEFAULT NEWID() Not Null,
	MilkTypeName NVARCHAR(50) Not Null,
	CreatedByID INT,
	CreatedOnDate DATETIME,
	UpdatedByID INT,
	UpdatedOnDate DATETIME,
	Status BIT
)
GO

--------------------------------------------------------------------------------------------------
-- Customer
CREATE TABLE TB_Customer
(
	CustomerID INT Primary Key IDENTITY(1,1),
	CustomerKeyID UNIQUEIDENTIFIER DEFAULT NEWID() Not Null,
	CustomerName NVARCHAR(150),
	MobileNumber NVARCHAR(15) Not Null,
	Address NVARCHAR(300),
	MilkTypeID INT Not Null CONSTRAINT FK_TB_Customer_TB_MilkType FOREIGN KEY REFERENCES TB_MilkType(MilkTypeID),
	RatePerUnit DECIMAL(10,2),
	DailyQuantity DECIMAL(10,2),
	CreatedByID INT,
	CreatedOnDate DATETIME,
	UpdatedByID INT,
	UpdatedOnDate DATETIME,
	Status BIT
)
GO

--------------------------------------------------------------------------------------------------
-- Unit
CREATE TABLE TB_Unit
(
	UnitID INT Primary Key IDENTITY(1,1),
	UnitKeyID UNIQUEIDENTIFIER DEFAULT NEWID() Not Null,
	UnitName NVARCHAR(50) Not Null,
	CreatedByID INT,
	CreatedOnDate DATETIME,
	UpdatedByID INT,
	UpdatedOnDate DATETIME,
	Status BIT
)
GO

--------------------------------------------------------------------------------------------------
-- Product
CREATE TABLE TB_Product
(
	ProductID INT Primary Key IDENTITY(1,1),
	ProductKeyID UNIQUEIDENTIFIER DEFAULT NEWID() Not Null,
	ProductName NVARCHAR(150) Not Null,
	UnitID INT Not Null CONSTRAINT FK_TB_Product_TB_Unit FOREIGN KEY REFERENCES TB_Unit(UnitID),
	RatePerUnit DECIMAL(10,2),
	CreatedByID INT,
	CreatedOnDate DATETIME,
	UpdatedByID INT,
	UpdatedOnDate DATETIME,
	Status BIT
)
GO
