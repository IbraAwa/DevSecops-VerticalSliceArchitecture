-- Pas de SET NOCOUNT ON : ExecuteNonQuery renvoie le nombre de lignes supprimées (0 = Id introuvable)
CREATE PROCEDURE [dbo].[Payslip_Delete]
    @Id INT
AS
BEGIN
    DELETE FROM [dbo].[Payslip]
    WHERE [Id] = @Id;
END
