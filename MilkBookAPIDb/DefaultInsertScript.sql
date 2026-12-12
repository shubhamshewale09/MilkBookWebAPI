GO
-- MilkBook default (seed) data. Safe to run once on an empty database.

-- Default Admin.
-- !! Login: mobile 9999999999 / password ChangeMe@123  -> change this password right after first login/setup !!
INSERT INTO TB_Admin(FullName, MobileNumber, EmailID, Password, CreatedOnDate, Status)
VALUES('Super Admin', '9999999999', NULL, 'ChangeMe@123', GETDATE(), 1)
GO

-- Default Milk Types.
INSERT INTO TB_MilkType(MilkTypeName, CreatedOnDate, Status)
VALUES('Cow', GETDATE(), 1),
	('Buffalo', GETDATE(), 1)
GO

-- Default Units.
INSERT INTO TB_Unit(UnitName, CreatedOnDate, Status)
VALUES('Litre', GETDATE(), 1),
	('Kg', GETDATE(), 1),
	('Piece', GETDATE(), 1)
GO
