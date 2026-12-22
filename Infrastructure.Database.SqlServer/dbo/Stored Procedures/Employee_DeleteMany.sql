-- @Ids : paramètre table (SqlDbType.Structured, TypeName = "dbo.IdList")
-- Pas de SET NOCOUNT ON : ExecuteNonQuery renvoie le nombre d'employés supprimés
CREATE PROCEDURE [dbo].[Employee_DeleteMany]
    @Ids [dbo].[IdList] READONLY
AS
BEGIN
    DELETE e
    FROM [dbo].[Employee] AS e
    INNER JOIN @Ids AS i ON i.[Id] = e.[Id];
END
