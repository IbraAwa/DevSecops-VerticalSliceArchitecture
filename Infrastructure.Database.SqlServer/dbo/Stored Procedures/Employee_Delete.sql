-- Les fiches de salaire de l'employé sont supprimées en cascade (FK_Payslip_Employee)
-- Pas de SET NOCOUNT ON : ExecuteNonQuery renvoie le nombre de lignes supprimées (0 = Id introuvable)
CREATE PROCEDURE [dbo].[Employee_Delete]
    @Id INT
AS
BEGIN
    DELETE FROM [dbo].[Employee]
    WHERE [Id] = @Id;
END
