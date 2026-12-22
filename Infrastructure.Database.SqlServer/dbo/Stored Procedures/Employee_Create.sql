-- Renvoie l'Id créé (ExecuteScalar)
CREATE PROCEDURE [dbo].[Employee_Create]
    @Firstname NVARCHAR (100),
    @Age       INT,
    @Email     NVARCHAR (355)
AS
BEGIN
    INSERT INTO [dbo].[Employee] ([Firstname], [Age], [Email])
    OUTPUT INSERTED.[Id]
    VALUES (@Firstname, @Age, @Email);
END
