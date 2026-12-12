
--------------------------------------------------------------------------
-- Login. @

CREATE OR ALTER PROCEDURE API_UserLogin
(
	@MobileNumber NVARCHAR(15),
	@Password NVARCHAR(50),
	@LoginFrom VARCHAR(50)  ---Admin, App
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @ID INT = NULL, @KeyID UNIQUEIDENTIFIER, @UserStatus BIT = NULL

	IF (@LoginFrom = 'Admin')
	BEGIN
		SELECT @ID = A.AdminID, @KeyID = A.AdminKeyID, @UserStatus = A.Status
		FROM TB_Admin A
		WHERE A.MobileNumber = @MobileNumber
			AND A.Status IS NOT NULL
			AND A.Password = @Password COLLATE Latin1_General_CS_AS

		IF (@ID IS NOT NULL AND @UserStatus = 1)
			SELECT A.AdminID AS UserID, A.AdminKeyID AS UserKeyID,
				A.FullName AS UserName,
				A.MobileNumber, A.EmailID, A.Status,
				CONVERT(VARCHAR(15), CAST(A.CreatedOnDate AS DATE), 103) AS CreatedOnDate
			FROM TB_Admin A
			WHERE A.AdminID = @ID
	END
	ELSE IF (@LoginFrom = 'App')
	BEGIN
		SELECT @ID = U.UserID, @KeyID = U.UserKeyID, @UserStatus = U.Status
		FROM TB_User U
		WHERE U.MobileNumber = @MobileNumber
			AND U.Status IS NOT NULL
			AND U.Password = @Password COLLATE Latin1_General_CS_AS

		IF (@ID IS NOT NULL AND @UserStatus = 1)
			SELECT U.UserID, U.UserKeyID,
				U.FullName AS UserName,
				U.MobileNumber, U.EmailID, U.Status,
				CONVERT(VARCHAR(15), CAST(U.CreatedOnDate AS DATE), 103) AS CreatedOnDate
			FROM TB_User U
			WHERE U.UserID = @ID
	END

	-- Same message for wrong mobile / wrong password / unknown LoginFrom so the API never reveals whether an account exists.
	IF (@ID IS NULL)
	BEGIN
		SELECT UserID = 0, ErrorMessage = 'Invalid mobile number or password.'
		RETURN;
	END

	IF (@UserStatus = 0)
		SELECT UserID = 0, ErrorMessage = 'User is Deactivated, please contact admin.'
END
GO

--------------------------------------------------------------------------
-- Get an active account by key 
CREATE OR ALTER PROCEDURE API_GetLoggedInUser
(
	@UserKeyID NVARCHAR(40),
	@LoginFrom VARCHAR(50)  ---Admin, App
)
AS
BEGIN
	SET NOCOUNT ON;

	IF (@LoginFrom = 'Admin')
		SELECT A.AdminID AS UserID, A.AdminKeyID AS UserKeyID, A.FullName AS UserName,
			A.MobileNumber, A.EmailID
		FROM TB_Admin A
		WHERE A.AdminKeyID = @UserKeyID AND A.Status = 1
	ELSE IF (@LoginFrom = 'App')
		SELECT U.UserID, U.UserKeyID, U.FullName AS UserName,
			U.MobileNumber, U.EmailID
		FROM TB_User U
		WHERE U.UserKeyID = @UserKeyID AND U.Status = 1
END
GO

---------------------------------------------------------------------------------------------------------
-- ADMIN

--------------------------------------------------------------------------
-- Add Update Admin
CREATE OR ALTER PROCEDURE AddUpdate_TB_Admin
(
	@UserKeyID NVARCHAR(40) = NULL,
	@AdminKeyID NVARCHAR(40) = NULL,
	@FullName NVARCHAR(150),
	@MobileNumber NVARCHAR(15),
	@EmailID NVARCHAR(50) = NULL,
	@Password NVARCHAR(50) = NULL
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @UserID INT = NULL;
	DECLARE @AdminID INT = NULL;

	-- Get internal logged in Admin ID from UserKeyID
	SELECT @UserID = AdminID FROM TB_Admin WHERE AdminKeyID = @UserKeyID;

	-- Get internal AdminID from AdminKeyID if provided
	IF @AdminKeyID IS NOT NULL
	BEGIN
		SELECT @AdminID = AdminID
		FROM TB_Admin
		WHERE AdminKeyID = @AdminKeyID;
	END

	BEGIN TRY
		BEGIN TRANSACTION;

		-- Updating a record that does not exist
		IF @AdminKeyID IS NOT NULL AND @AdminID IS NULL
		BEGIN
			RAISERROR('Not Found : Admin record not found.', 16, 1);
			RETURN;
		END

		-- Password is mandatory while adding, optional (keeps old one) while updating
		IF @AdminID IS NULL AND ISNULL(@Password, '') = ''
		BEGIN
			RAISERROR('Validation : Password is required.', 16, 1);
			RETURN;
		END

		IF LEN(ISNULL(@Password, '')) > 32
		BEGIN
			RAISERROR('Validation : Password cannot be more than 32 characters.', 16, 1);
			RETURN;
		END

		-- Check for duplicate MobileNumber (login is by mobile number, so it must be unique)
		IF EXISTS (
			SELECT 1 FROM TB_Admin
			WHERE MobileNumber = @MobileNumber AND Status IS NOT NULL
				AND (@AdminID IS NULL OR AdminID != @AdminID)
		)
		BEGIN
			RAISERROR('Already exists : Admin with this mobile number already exists.', 16, 1);
			RETURN;
		END

		-- Insert or Update
		IF @AdminID IS NULL
		BEGIN
			SET @AdminKeyID = NEWID();  -- Generate new key

			INSERT INTO TB_Admin (
				AdminKeyID,
				FullName,
				MobileNumber,
				EmailID,
				Password,
				CreatedByID,
				CreatedOnDate,
				Status
			)
			VALUES (
				@AdminKeyID,
				@FullName,
				@MobileNumber,
				@EmailID,
				@Password,
				@UserID,
				GETDATE(),
				1
			);

			-- Get new AdminID
			SET @AdminID = SCOPE_IDENTITY();
		END
		ELSE
		BEGIN
			UPDATE TB_Admin
			SET
				FullName = @FullName,
				MobileNumber = @MobileNumber,
				EmailID = @EmailID,
				Password = ISNULL(NULLIF(@Password, ''), Password),
				UpdatedByID = @UserID,
				UpdatedOnDate = GETDATE()
			WHERE AdminID = @AdminID;
		END

		COMMIT TRANSACTION;

		-- Return the AdminKeyID (not AdminID)
		SELECT AdminKeyID FROM TB_Admin WHERE AdminID = @AdminID;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

		DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
		DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
		DECLARE @ErrorState INT = ERROR_STATE();

		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
	END CATCH
END
GO

--------------------------------------------------------------------------
-- Admin Get Model
-- EXEC API_GetAdminByID '<AdminKeyID>'
CREATE OR ALTER PROCEDURE API_GetAdminByID
(
	@AdminKeyID NVARCHAR(40) = NULL
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @AdminID INT;

	SELECT @AdminID = AdminID
	FROM TB_Admin
	WHERE AdminKeyID = @AdminKeyID;

	SELECT
		A.AdminKeyID,
		A.FullName,
		A.MobileNumber,
		A.EmailID
	FROM TB_Admin A
	WHERE A.Status IS NOT NULL
		AND A.AdminID = @AdminID;
END
GO

--------------------------------------------------------------------------
-- Admin List
-- EXEC API_GetAdminList @PageNo = 0, @PageSize = 10
CREATE OR ALTER PROCEDURE API_GetAdminList
(
	@PageNo INT = NULL,
	@PageSize INT = NULL,
	@SearchKeyword NVARCHAR(50) = NULL,
	@FromDate DATETIME = NULL,
	@ToDate DATETIME = NULL
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Start INT, @End INT;
	SET @Start = ((ISNULL(@PageNo, 0)) * ISNULL(@PageSize, 30)) + 1;
	SET @End = (ISNULL(@PageNo, 0) + 1) * ISNULL(@PageSize, 30);

	;WITH cteAdmin AS
	(
		SELECT
			ROW_NUMBER() OVER (ORDER BY A.AdminID DESC) AS [Row],
			A.AdminKeyID,
			A.FullName,
			A.MobileNumber,
			A.EmailID,
			CONVERT(NVARCHAR(20), CAST(A.CreatedOnDate AS DATE), 103) AS CreatedOnDate,
			A.Status
		FROM TB_Admin A
		WHERE
			A.Status IS NOT NULL
			AND (
				A.FullName LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
				OR A.MobileNumber LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
				OR A.EmailID LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
			)
			AND ISNULL(CAST(A.CreatedOnDate AS DATE), NULL)
				BETWEEN ISNULL(CAST(@FromDate AS DATE), ISNULL(A.CreatedOnDate, NULL))
					AND ISNULL(CAST(@ToDate AS DATE), ISNULL(A.CreatedOnDate, NULL))
	)

	SELECT DS.*, TotalCount = (SELECT COUNT(*) FROM cteAdmin)
	FROM cteAdmin DS
	WHERE DS.[Row] BETWEEN @Start AND @End
END
GO

--------------------------------------------------------------------------
-- Change Admin Status (Active <-> Inactive)
CREATE OR ALTER PROCEDURE Change_TB_Admin_Status
(
	@AdminKeyID NVARCHAR(40)
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @AdminID INT = NULL;
	DECLARE @Status BIT;


	SELECT @AdminID = AdminID
	FROM TB_Admin
	WHERE AdminKeyID = @AdminKeyID;

	-- Check if the Admin exists
	IF @AdminID IS NULL
	BEGIN
		RAISERROR('Not Found : Admin record not found.', 16, 1);
		RETURN;
	END

	-- An admin must not deactivate his/her own account (would lock the admin out)
	IF @AdminID = @AdminID
	BEGIN
		RAISERROR('Validation : You cannot change the status of your own account.', 16, 1);
		RETURN;
	END

	-- Get current status and flip it
	SELECT @Status = CASE WHEN Status = 0 THEN 1 ELSE 0 END
	FROM TB_Admin
	WHERE AdminID = @AdminID;

	BEGIN TRY
		BEGIN TRANSACTION;

		UPDATE TB_Admin
		SET
			Status = @Status
			
		WHERE AdminID = @AdminID;

		COMMIT TRANSACTION;

		-- Return updated status
		SELECT
			AdminKeyID,
			Status AS NewStatus
		FROM TB_Admin
		WHERE AdminID = @AdminID;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

		DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
		DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
		DECLARE @ErrorState INT = ERROR_STATE();

		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
	END CATCH
END
GO

--------------------------------------------------------------------------
-- Admin Lookup List (active only)
CREATE OR ALTER PROCEDURE API_AdminLookupList
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		A.AdminID,
		A.AdminKeyID,
		A.FullName AS AdminName
	FROM TB_Admin A
	WHERE A.Status = 1
	ORDER BY A.FullName ASC
END
GO

---------------------------------------------------------------------------------------------------------
-- ADMIN

--------------------------------------------------------------------------
-- Add Update User
CREATE OR ALTER PROCEDURE AddUpdate_TB_User
(
	@UserKeyID NVARCHAR(40) = NULL,
	@AppUserKeyID NVARCHAR(40) = NULL,
	@FullName NVARCHAR(150),
	@MobileNumber NVARCHAR(15),
	@EmailID NVARCHAR(50) = NULL,
	@Password NVARCHAR(50) = NULL,
	@BusinessName NVARCHAR(150) = NULL,
	@BusinessAddress NVARCHAR(300) = NULL
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @UserID INT = NULL;
	DECLARE @AppUserID INT = NULL;

	-- Get internal logged in Admin ID from UserKeyID
	SELECT @UserID = AdminID FROM TB_Admin WHERE AdminKeyID = @UserKeyID;

	-- Get internal UserID from UserKeyID if provided
	IF @AppUserKeyID IS NOT NULL
	BEGIN
		SELECT @AppUserID = UserID
		FROM TB_User
		WHERE UserKeyID = @AppUserKeyID;
	END

	BEGIN TRY
		BEGIN TRANSACTION;

		-- Updating a record that does not exist
		IF @AppUserKeyID IS NOT NULL AND @AppUserID IS NULL
		BEGIN
			RAISERROR('Not Found : User record not found.', 16, 1);
			RETURN;
		END

		-- Password is mandatory while adding, optional (keeps old one) while updating
		IF @AppUserID IS NULL AND ISNULL(@Password, '') = ''
		BEGIN
			RAISERROR('Validation : Password is required.', 16, 1);
			RETURN;
		END

		IF LEN(ISNULL(@Password, '')) > 32
		BEGIN
			RAISERROR('Validation : Password cannot be more than 32 characters.', 16, 1);
			RETURN;
		END

		-- Check for duplicate MobileNumber (login is by mobile number, so it must be unique)
		IF EXISTS (
			SELECT 1 FROM TB_User
			WHERE MobileNumber = @MobileNumber AND Status IS NOT NULL
				AND (@AppUserID IS NULL OR UserID != @AppUserID)
		)
		BEGIN
			RAISERROR('Already exists : User with this mobile number already exists.', 16, 1);
			RETURN;
		END

		-- Insert or Update
		IF @AppUserID IS NULL
		BEGIN
			SET @AppUserKeyID = NEWID();  -- Generate new key

			INSERT INTO TB_User (
				UserKeyID,
				FullName,
				MobileNumber,
				EmailID,
				Password,
				BusinessName,
				BusinessAddress,
				CreatedByID,
				CreatedOnDate,
				Status
			)
			VALUES (
				@AppUserKeyID,
				@FullName,
				@MobileNumber,
				@EmailID,
				@Password,
				@BusinessName,
				@BusinessAddress,
				@UserID,
				GETDATE(),
				1
			);

			-- Get new UserID
			SET @AppUserID = SCOPE_IDENTITY();
		END
		ELSE
		BEGIN
			UPDATE TB_User
			SET
				FullName = @FullName,
				MobileNumber = @MobileNumber,
				EmailID = @EmailID,
				Password = ISNULL(NULLIF(@Password, ''), Password),
				BusinessName = @BusinessName,
				BusinessAddress = @BusinessAddress,
				UpdatedByID = @UserID,
				UpdatedOnDate = GETDATE()
			WHERE UserID = @AppUserID;
		END

		COMMIT TRANSACTION;

		-- Return the UserKeyID (not UserID)
		SELECT UserKeyID FROM TB_User WHERE UserID = @AppUserID;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

		DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
		DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
		DECLARE @ErrorState INT = ERROR_STATE();

		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
	END CATCH
END
GO

--------------------------------------------------------------------------
-- User Get Model
-- EXEC API_GetUserByID '<UserKeyID>'
CREATE OR ALTER PROCEDURE API_GetUserByID
(
	@AppUserKeyID NVARCHAR(40) = NULL
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @AppUserID INT;

	SELECT @AppUserID = UserID
	FROM TB_User
	WHERE UserKeyID = @AppUserKeyID;

	SELECT
		U.UserKeyID,
		U.FullName,
		U.MobileNumber,
		U.EmailID,
		U.BusinessName,
		U.BusinessAddress
	FROM TB_User U
	WHERE U.Status IS NOT NULL
		AND U.UserID = @AppUserID;
END
GO

--------------------------------------------------------------------------
-- User List
-- EXEC API_GetUserList @PageNo = 0, @PageSize = 10
CREATE OR ALTER PROCEDURE API_GetUserList
(
	@PageNo INT = NULL,
	@PageSize INT = NULL,
	@SearchKeyword NVARCHAR(50) = NULL,
	@FromDate DATETIME = NULL,
	@ToDate DATETIME = NULL
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Start INT, @End INT;
	SET @Start = ((ISNULL(@PageNo, 0)) * ISNULL(@PageSize, 30)) + 1;
	SET @End = (ISNULL(@PageNo, 0) + 1) * ISNULL(@PageSize, 30);

	;WITH cteUser AS
	(
		SELECT
			ROW_NUMBER() OVER (ORDER BY U.UserID DESC) AS [Row],
			U.UserKeyID,
			U.FullName,
			U.MobileNumber,
			U.EmailID,
			U.BusinessName,
			U.BusinessAddress,
			CONVERT(NVARCHAR(20), CAST(U.CreatedOnDate AS DATE), 103) AS CreatedOnDate,
			U.Status
		FROM TB_User U
		WHERE
			U.Status IS NOT NULL
			AND (
				U.FullName LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
				OR U.MobileNumber LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
				OR U.EmailID LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
				OR U.BusinessName LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
				OR U.BusinessAddress LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
			)
			AND ISNULL(CAST(U.CreatedOnDate AS DATE), NULL)
				BETWEEN ISNULL(CAST(@FromDate AS DATE), ISNULL(U.CreatedOnDate, NULL))
					AND ISNULL(CAST(@ToDate AS DATE), ISNULL(U.CreatedOnDate, NULL))
	)

	SELECT DS.*, TotalCount = (SELECT COUNT(*) FROM cteUser)
	FROM cteUser DS
	WHERE DS.[Row] BETWEEN @Start AND @End
END
GO

--------------------------------------------------------------------------
-- Change User Status (Active <-> Inactive)
CREATE OR ALTER PROCEDURE Change_TB_User_Status
(
	@AppUserKeyID NVARCHAR(40)
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @AppUserID INT = NULL;
	DECLARE @Status BIT;


	SELECT @AppUserID = UserID
	FROM TB_User
	WHERE UserKeyID = @AppUserKeyID;

	-- Check if the User exists
	IF @AppUserID IS NULL
	BEGIN
		RAISERROR('Not Found : User record not found.', 16, 1);
		RETURN;
	END


	-- Get current status and flip it
	SELECT @Status = CASE WHEN Status = 0 THEN 1 ELSE 0 END
	FROM TB_User
	WHERE UserID = @AppUserID;

	BEGIN TRY
		BEGIN TRANSACTION;

		UPDATE TB_User
		SET
			Status = @Status	
		WHERE UserID = @AppUserID;

		COMMIT TRANSACTION;

		-- Return updated status
		SELECT
			UserKeyID,
			Status AS NewStatus
		FROM TB_User
		WHERE UserID = @AppUserID;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

		DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
		DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
		DECLARE @ErrorState INT = ERROR_STATE();

		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
	END CATCH
END
GO

--------------------------------------------------------------------------
-- User Lookup List (active only)
CREATE OR ALTER PROCEDURE API_UserLookupList
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		U.UserID,
		U.UserKeyID,
		U.FullName AS UserName
	FROM TB_User U
	WHERE U.Status = 1
	ORDER BY U.FullName ASC
END
GO


---------------------------------------------------------------------------------------------------------
-- CUSTOMER

--------------------------------------------------------------------------
-- Add Update Customer
CREATE OR ALTER PROCEDURE AddUpdate_TB_Customer
(
	@UserKeyID NVARCHAR(40) = NULL,
	@CustomerKeyID NVARCHAR(40) = NULL,
	@CustomerName NVARCHAR(150),
	@MobileNumber NVARCHAR(15),
	@Address NVARCHAR(300) = NULL,
	@MilkTypeID INT,
	@RatePerUnit DECIMAL(10,2),
	@DailyQuantity DECIMAL(10,2)
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @UserID INT = NULL;
	DECLARE @CustomerID INT = NULL;

	-- Get internal logged in Admin ID from UserKeyID
	SELECT @UserID = AdminID FROM TB_Admin WHERE AdminKeyID = @UserKeyID;

	-- Get internal CustomerID from CustomerKeyID if provided
	IF @CustomerKeyID IS NOT NULL
	BEGIN
		SELECT @CustomerID = CustomerID
		FROM TB_Customer
		WHERE CustomerKeyID = @CustomerKeyID;
	END

	BEGIN TRY
		BEGIN TRANSACTION;

		-- Updating a record that does not exist
		IF @CustomerKeyID IS NOT NULL AND @CustomerID IS NULL
		BEGIN
			RAISERROR('Not Found : Customer record not found.', 16, 1);
			RETURN;
		END

		-- Milk type must exist and be active
		IF NOT EXISTS (SELECT 1 FROM TB_MilkType WHERE MilkTypeID = @MilkTypeID AND Status = 1)
		BEGIN
			RAISERROR('Validation : Invalid milk type.', 16, 1);
			RETURN;
		END

		IF @RatePerUnit <= 0
		BEGIN
			RAISERROR('Validation : Rate per unit must be greater than 0.', 16, 1);
			RETURN;
		END

		IF @DailyQuantity <= 0
		BEGIN
			RAISERROR('Validation : Daily quantity must be greater than 0.', 16, 1);
			RETURN;
		END

		-- Check for duplicate MobileNumber
		IF EXISTS (
			SELECT 1 FROM TB_Customer
			WHERE MobileNumber = @MobileNumber AND Status IS NOT NULL
				AND (@CustomerID IS NULL OR CustomerID != @CustomerID)
		)
		BEGIN
			RAISERROR('Already exists : Customer with this mobile number already exists.', 16, 1);
			RETURN;
		END

		-- Insert or Update
		IF @CustomerID IS NULL
		BEGIN
			SET @CustomerKeyID = NEWID();  -- Generate new key

			INSERT INTO TB_Customer (
				CustomerKeyID,
				CustomerName,
				MobileNumber,
				Address,
				MilkTypeID,
				RatePerUnit,
				DailyQuantity,
				CreatedByID,
				CreatedOnDate,
				Status
			)
			VALUES (
				@CustomerKeyID,
				@CustomerName,
				@MobileNumber,
				@Address,
				@MilkTypeID,
				@RatePerUnit,
				@DailyQuantity,
				@UserID,
				GETDATE(),
				1
			);

			-- Get new CustomerID
			SET @CustomerID = SCOPE_IDENTITY();
		END
		ELSE
		BEGIN
			UPDATE TB_Customer
			SET
				CustomerName = @CustomerName,
				MobileNumber = @MobileNumber,
				Address = @Address,
				MilkTypeID = @MilkTypeID,
				RatePerUnit = @RatePerUnit,
				DailyQuantity = @DailyQuantity,
				UpdatedByID = @UserID,
				UpdatedOnDate = GETDATE()
			WHERE CustomerID = @CustomerID;
		END

		COMMIT TRANSACTION;

		-- Return the CustomerKeyID (not CustomerID)
		SELECT CustomerKeyID FROM TB_Customer WHERE CustomerID = @CustomerID;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

		DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
		DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
		DECLARE @ErrorState INT = ERROR_STATE();

		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
	END CATCH
END
GO

--------------------------------------------------------------------------
-- Customer Get Model
-- EXEC API_GetCustomerByID '<CustomerKeyID>'
CREATE OR ALTER PROCEDURE API_GetCustomerByID
(
	@CustomerKeyID NVARCHAR(40) = NULL
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @CustomerID INT;

	SELECT @CustomerID = CustomerID
	FROM TB_Customer
	WHERE CustomerKeyID = @CustomerKeyID;

	SELECT
		C.CustomerKeyID,
		C.CustomerName,
		C.MobileNumber,
		C.Address,
		C.MilkTypeID,
		C.RatePerUnit,
		C.DailyQuantity
	FROM TB_Customer C
	WHERE C.Status IS NOT NULL
		AND C.CustomerID = @CustomerID;
END
GO

--------------------------------------------------------------------------
-- Customer List
-- EXEC API_GetCustomerList @PageNo = 0, @PageSize = 10
CREATE OR ALTER PROCEDURE API_GetCustomerList
(
	@PageNo INT = NULL,
	@PageSize INT = NULL,
	@SearchKeyword NVARCHAR(50) = NULL,
	@FromDate DATETIME = NULL,
	@ToDate DATETIME = NULL
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Start INT, @End INT;
	SET @Start = ((ISNULL(@PageNo, 0)) * ISNULL(@PageSize, 30)) + 1;
	SET @End = (ISNULL(@PageNo, 0) + 1) * ISNULL(@PageSize, 30);

	;WITH cteCustomer AS
	(
		SELECT
			ROW_NUMBER() OVER (ORDER BY C.CustomerID DESC) AS [Row],
			C.CustomerKeyID,
			C.CustomerName,
			C.MobileNumber,
			C.Address,
			C.MilkTypeID,
			M.MilkTypeName,
			C.RatePerUnit,
			C.DailyQuantity,
			CONVERT(NVARCHAR(20), CAST(C.CreatedOnDate AS DATE), 103) AS CreatedOnDate,
			C.Status
		FROM TB_Customer C
		INNER JOIN TB_MilkType M ON M.MilkTypeID = C.MilkTypeID
		WHERE
			C.Status IS NOT NULL
			AND (
				C.CustomerName LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
				OR C.MobileNumber LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
				OR C.Address LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
				OR M.MilkTypeName LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
			)
			AND ISNULL(CAST(C.CreatedOnDate AS DATE), NULL)
				BETWEEN ISNULL(CAST(@FromDate AS DATE), ISNULL(C.CreatedOnDate, NULL))
					AND ISNULL(CAST(@ToDate AS DATE), ISNULL(C.CreatedOnDate, NULL))
	)

	SELECT DS.*, TotalCount = (SELECT COUNT(*) FROM cteCustomer)
	FROM cteCustomer DS
	WHERE DS.[Row] BETWEEN @Start AND @End
END
GO

--------------------------------------------------------------------------
-- Change Customer Status (Active <-> Inactive)
CREATE OR ALTER PROCEDURE Change_TB_Customer_Status
(
	@CustomerKeyID NVARCHAR(40)
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @CustomerID INT = NULL;
	DECLARE @Status BIT;


	SELECT @CustomerID = CustomerID
	FROM TB_Customer
	WHERE CustomerKeyID = @CustomerKeyID;

	-- Check if the Customer exists
	IF @CustomerID IS NULL
	BEGIN
		RAISERROR('Not Found : Customer record not found.', 16, 1);
		RETURN;
	END

	-- Get current status and flip it
	SELECT @Status = CASE WHEN Status = 0 THEN 1 ELSE 0 END
	FROM TB_Customer
	WHERE CustomerID = @CustomerID;

	BEGIN TRY
		BEGIN TRANSACTION;

		UPDATE TB_Customer
		SET
			Status = @Status
		WHERE CustomerID = @CustomerID;

		COMMIT TRANSACTION;

		-- Return updated status
		SELECT
			CustomerKeyID,
			Status AS NewStatus
		FROM TB_Customer
		WHERE CustomerID = @CustomerID;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

		DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
		DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
		DECLARE @ErrorState INT = ERROR_STATE();

		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
	END CATCH
END
GO

--------------------------------------------------------------------------
-- Customer Lookup List (active only)
CREATE OR ALTER PROCEDURE API_CustomerLookupList
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		C.CustomerID,
		C.CustomerKeyID,
		C.CustomerName
	FROM TB_Customer C
	WHERE C.Status = 1
	ORDER BY C.CustomerName ASC
END
GO

---------------------------------------------------------------------------------------------------------
-- PRODUCT

--------------------------------------------------------------------------
-- Add Update Product
CREATE OR ALTER PROCEDURE AddUpdate_TB_Product
(
	@UserKeyID NVARCHAR(40) = NULL,
	@ProductKeyID NVARCHAR(40) = NULL,
	@ProductName NVARCHAR(150),
	@UnitID INT,
	@RatePerUnit DECIMAL(10,2)
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @UserID INT = NULL;
	DECLARE @ProductID INT = NULL;

	-- Get internal logged in Admin ID from UserKeyID
	SELECT @UserID = AdminID FROM TB_Admin WHERE AdminKeyID = @UserKeyID;

	-- Get internal ProductID from ProductKeyID if provided
	IF @ProductKeyID IS NOT NULL
	BEGIN
		SELECT @ProductID = ProductID
		FROM TB_Product
		WHERE ProductKeyID = @ProductKeyID;
	END

	BEGIN TRY
		BEGIN TRANSACTION;

		-- Updating a record that does not exist
		IF @ProductKeyID IS NOT NULL AND @ProductID IS NULL
		BEGIN
			RAISERROR('Not Found : Product record not found.', 16, 1);
			RETURN;
		END

		-- Unit must exist and be active
		IF NOT EXISTS (SELECT 1 FROM TB_Unit WHERE UnitID = @UnitID AND Status = 1)
		BEGIN
			RAISERROR('Validation : Invalid unit.', 16, 1);
			RETURN;
		END

		IF @RatePerUnit <= 0
		BEGIN
			RAISERROR('Validation : Rate per unit must be greater than 0.', 16, 1);
			RETURN;
		END

		-- Check for duplicate ProductName
		IF EXISTS (
			SELECT 1 FROM TB_Product
			WHERE ProductName = @ProductName AND Status IS NOT NULL
				AND (@ProductID IS NULL OR ProductID != @ProductID)
		)
		BEGIN
			RAISERROR('Already exists : Product with this name already exists.', 16, 1);
			RETURN;
		END

		-- Insert or Update
		IF @ProductID IS NULL
		BEGIN
			SET @ProductKeyID = NEWID();  -- Generate new key

			INSERT INTO TB_Product (
				ProductKeyID,
				ProductName,
				UnitID,
				RatePerUnit,
				CreatedByID,
				CreatedOnDate,
				Status
			)
			VALUES (
				@ProductKeyID,
				@ProductName,
				@UnitID,
				@RatePerUnit,
				@UserID,
				GETDATE(),
				1
			);

			-- Get new ProductID
			SET @ProductID = SCOPE_IDENTITY();
		END
		ELSE
		BEGIN
			UPDATE TB_Product
			SET
				ProductName = @ProductName,
				UnitID = @UnitID,
				RatePerUnit = @RatePerUnit,
				UpdatedByID = @UserID,
				UpdatedOnDate = GETDATE()
			WHERE ProductID = @ProductID;
		END

		COMMIT TRANSACTION;

		-- Return the ProductKeyID (not ProductID)
		SELECT ProductKeyID FROM TB_Product WHERE ProductID = @ProductID;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

		DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
		DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
		DECLARE @ErrorState INT = ERROR_STATE();

		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
	END CATCH
END
GO

--------------------------------------------------------------------------
-- Product Get Model
-- EXEC API_GetProductByID '<ProductKeyID>'
CREATE OR ALTER PROCEDURE API_GetProductByID
(
	@ProductKeyID NVARCHAR(40) = NULL
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @ProductID INT;

	SELECT @ProductID = ProductID
	FROM TB_Product
	WHERE ProductKeyID = @ProductKeyID;

	SELECT
		P.ProductKeyID,
		P.ProductName,
		P.UnitID,
		P.RatePerUnit
	FROM TB_Product P
	WHERE P.Status IS NOT NULL
		AND P.ProductID = @ProductID;
END
GO

--------------------------------------------------------------------------
-- Product List
-- EXEC API_GetProductList @PageNo = 0, @PageSize = 10
CREATE OR ALTER PROCEDURE API_GetProductList
(
	@PageNo INT = NULL,
	@PageSize INT = NULL,
	@SearchKeyword NVARCHAR(50) = NULL,
	@FromDate DATETIME = NULL,
	@ToDate DATETIME = NULL
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @Start INT, @End INT;
	SET @Start = ((ISNULL(@PageNo, 0)) * ISNULL(@PageSize, 30)) + 1;
	SET @End = (ISNULL(@PageNo, 0) + 1) * ISNULL(@PageSize, 30);

	;WITH cteProduct AS
	(
		SELECT
			ROW_NUMBER() OVER (ORDER BY P.ProductID DESC) AS [Row],
			P.ProductKeyID,
			P.ProductName,
			P.UnitID,
			U.UnitName,
			P.RatePerUnit,
			CONVERT(NVARCHAR(20), CAST(P.CreatedOnDate AS DATE), 103) AS CreatedOnDate,
			P.Status
		FROM TB_Product P
		INNER JOIN TB_Unit U ON U.UnitID = P.UnitID
		WHERE
			P.Status IS NOT NULL
			AND (
				P.ProductName LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
				OR U.UnitName LIKE '%' + ISNULL(@SearchKeyword, '') + '%'
			)
			AND ISNULL(CAST(P.CreatedOnDate AS DATE), NULL)
				BETWEEN ISNULL(CAST(@FromDate AS DATE), ISNULL(P.CreatedOnDate, NULL))
					AND ISNULL(CAST(@ToDate AS DATE), ISNULL(P.CreatedOnDate, NULL))
	)

	SELECT DS.*, TotalCount = (SELECT COUNT(*) FROM cteProduct)
	FROM cteProduct DS
	WHERE DS.[Row] BETWEEN @Start AND @End
END
GO

--------------------------------------------------------------------------
-- Change Product Status (Active <-> Inactive)
CREATE OR ALTER PROCEDURE Change_TB_Product_Status
(
	@ProductKeyID NVARCHAR(40)
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @ProductID INT = NULL;
	DECLARE @Status BIT;


	SELECT @ProductID = ProductID
	FROM TB_Product
	WHERE ProductKeyID = @ProductKeyID;

	-- Check if the Product exists
	IF @ProductID IS NULL
	BEGIN
		RAISERROR('Not Found : Product record not found.', 16, 1);
		RETURN;
	END

	-- Get current status and flip it
	SELECT @Status = CASE WHEN Status = 0 THEN 1 ELSE 0 END
	FROM TB_Product
	WHERE ProductID = @ProductID;

	BEGIN TRY
		BEGIN TRANSACTION;

		UPDATE TB_Product
		SET
			Status = @Status
		WHERE ProductID = @ProductID;

		COMMIT TRANSACTION;

		-- Return updated status
		SELECT
			ProductKeyID,
			Status AS NewStatus
		FROM TB_Product
		WHERE ProductID = @ProductID;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

		DECLARE @ErrorMessage NVARCHAR(4000) = ERROR_MESSAGE();
		DECLARE @ErrorSeverity INT = ERROR_SEVERITY();
		DECLARE @ErrorState INT = ERROR_STATE();

		RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
	END CATCH
END
GO

--------------------------------------------------------------------------
-- Product Lookup List (active only)
CREATE OR ALTER PROCEDURE API_ProductLookupList
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		P.ProductID,
		P.ProductKeyID,
		P.ProductName
	FROM TB_Product P
	WHERE P.Status = 1
	ORDER BY P.ProductName ASC
END
GO

---------------------------------------------------------------------------------------------------------
-- MASTER LOOKUP LIST

--------------------------------------------------------------------------
-- Unit Lookup List (active only)
CREATE OR ALTER PROCEDURE API_UnitLookupList
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		U.UnitID,
		U.UnitKeyID,
		U.UnitName
	FROM TB_Unit U
	WHERE U.Status = 1
	ORDER BY U.UnitName ASC
END
GO

--------------------------------------------------------------------------
-- Milk Type Lookup List (active only)
CREATE OR ALTER PROCEDURE API_MilkTypeLookupList
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		M.MilkTypeID,
		M.MilkTypeKeyID,
		M.MilkTypeName
	FROM TB_MilkType M
	WHERE M.Status = 1
	ORDER BY M.MilkTypeName ASC
END
GO
