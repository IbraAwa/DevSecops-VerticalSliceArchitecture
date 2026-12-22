-- Renvoie l'Id créé (ExecuteScalar)
CREATE PROCEDURE [dbo].[Payslip_Create]
    @EmployeeId         INT,
    @JointCommittee     VARCHAR (10),
    @MonthlySalary      DECIMAL (10, 2),
    @HourlyWage         DECIMAL (8, 2),
    @PayPeriod          DATE,
    @HoursWorked        DECIMAL (6, 2),
    @RemainingLeaveDays DECIMAL (4, 1)
AS
BEGIN
    INSERT INTO [dbo].[Payslip]
        ([EmployeeId], [JointCommittee], [MonthlySalary], [HourlyWage], [PayPeriod], [HoursWorked], [RemainingLeaveDays])
    OUTPUT INSERTED.[Id]
    VALUES
        (@EmployeeId, @JointCommittee, @MonthlySalary, @HourlyWage, @PayPeriod, @HoursWorked, @RemainingLeaveDays);
END
