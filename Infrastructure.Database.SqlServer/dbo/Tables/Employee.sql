CREATE TABLE [dbo].[Employee]
(
    [Id]        INT            IDENTITY (1, 1) NOT NULL,
    [Firstname] NVARCHAR (100) NOT NULL,
    [Age]       INT            NOT NULL,
    [Email]     NVARCHAR (355) NOT NULL,

    CONSTRAINT [PK_Employee] PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT [UQ_Employee_Email] UNIQUE ([Email]),
    CONSTRAINT [CK_Employee_Firstname] CHECK (LEN([Firstname]) > 0),
    CONSTRAINT [CK_Employee_Age] CHECK ([Age] BETWEEN 16 AND 120)
);
