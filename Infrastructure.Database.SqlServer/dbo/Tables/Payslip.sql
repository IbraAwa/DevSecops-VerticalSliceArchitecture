CREATE TABLE [dbo].[Payslip]
(
    [Id]                 INT            IDENTITY (1, 1) NOT NULL,
    [EmployeeId]         INT            NOT NULL,
    -- Commission paritaire (ex : '200', '302')
    [JointCommittee]     VARCHAR (10)   NOT NULL,
    [MonthlySalary]      DECIMAL (10, 2) NOT NULL,
    [HourlyWage]         DECIMAL (8, 2)  NOT NULL,
    -- Mois de la fiche : toujours le 1er du mois (ex : 2026-12-01)
    [PayPeriod]          DATE           NOT NULL,
    [HoursWorked]        DECIMAL (6, 2)  NOT NULL,
    -- Décimal pour permettre les demi-jours
    [RemainingLeaveDays] DECIMAL (4, 1)  NOT NULL,

    CONSTRAINT [PK_Payslip] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [FK_Payslip_Employee] FOREIGN KEY ([EmployeeId])
        REFERENCES [dbo].[Employee] ([Id]) ON DELETE CASCADE,
    -- Une seule fiche par employé et par mois
    CONSTRAINT [UQ_Payslip_Employee_PayPeriod] UNIQUE ([EmployeeId], [PayPeriod]),
    CONSTRAINT [CK_Payslip_PayPeriod_FirstOfMonth] CHECK (DAY([PayPeriod]) = 1),
    CONSTRAINT [CK_Payslip_MonthlySalary] CHECK ([MonthlySalary] >= 0),
    CONSTRAINT [CK_Payslip_HourlyWage] CHECK ([HourlyWage] >= 0),
    CONSTRAINT [CK_Payslip_HoursWorked] CHECK ([HoursWorked] >= 0),
    CONSTRAINT [CK_Payslip_RemainingLeaveDays] CHECK ([RemainingLeaveDays] >= 0)
);
