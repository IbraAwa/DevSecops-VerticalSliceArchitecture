-- Pas de SET NOCOUNT ON : ExecuteNonQuery renvoie le nombre de lignes modifiées (0 = Id introuvable)
CREATE PROCEDURE [dbo].[Employee_Update]
    @Id        INT,
    @Firstname NVARCHAR (100),
    @Age       INT,
    @Email     NVARCHAR (355)
AS
BEGIN
    UPDATE [dbo].[Employee]
    SET [Firstname] = @Firstname,
        [Age]       = @Age,
        [Email]     = @Email
    WHERE [Id] = @Id;
END
