-- L'employé d'une fiche ne change pas : seul le contenu de la fiche est modifiable
-- Pas de SET NOCOUNT ON : ExecuteNonQuery renvoie le nombre de lignes modifiées (0 = Id introuvable)
CREATE PROCEDURE [dbo].[Payslip_Update]
    @Id                 INT,
    @JointCommittee     VARCHAR (10),
    @MonthlySalary      DECIMAL (10, 2),
    @HourlyWage         DECIMAL (8, 2),
    @PayPeriod          DATE,
    @HoursWorked        DECIMAL (6, 2),
    @RemainingLeaveDays DECIMAL (4, 1)
AS
BEGIN
    UPDATE [dbo].[Payslip]
    SET [JointCommittee]     = @JointCommittee,
        [MonthlySalary]      = @MonthlySalary,
        [HourlyWage]         = @HourlyWage,
        [PayPeriod]          = @PayPeriod,
        [HoursWorked]        = @HoursWorked,
        [RemainingLeaveDays] = @RemainingLeaveDays
    WHERE [Id] = @Id;
END
