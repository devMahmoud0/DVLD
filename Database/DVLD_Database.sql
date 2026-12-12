/*
    DVLD Database Setup Script
    Creates the database, tables, seed data, constraints, views, and stored procedures.

    Requirements:
      - SQL Server 2012 or later.
      - Run this script in SQL Server Management Studio (SSMS).
      - Make sure a database named DVLD does not already exist on this instance.

    Note:
      - This script preserves the schema and seed data from the supplied script.
      - It does not create SQL Server logins or Windows users.
*/

USE [master];
GO

CREATE DATABASE [DVLD];
GO

USE [DVLD];
GO

/****** Object:  Table [dbo].[TestAppointments]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TestAppointments](
	[TestAppointmentID] [int] IDENTITY(1,1) NOT NULL,
	[TestTypeID] [int] NOT NULL,
	[LocalDrivingLicenseApplicationID] [int] NOT NULL,
	[AppointmentDate] [datetime] NOT NULL,
	[PaidFees] [smallmoney] NOT NULL,
	[CreatedByUserID] [int] NOT NULL,
	[IsLocked] [bit] NOT NULL,
	[RetakeTestApplicationID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[TestAppointmentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Tests]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Tests](
	[TestID] [int] IDENTITY(1,1) NOT NULL,
	[TestAppointmentID] [int] NOT NULL,
	[TestResult] [bit] NOT NULL,
	[Notes] [nvarchar](400) NULL,
	[CreatedByUserID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[TestID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[People]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[People](
	[PersonID] [int] IDENTITY(1,1) NOT NULL,
	[NationalNo] [nvarchar](50) NOT NULL,
	[FirstName] [nvarchar](20) NOT NULL,
	[SecondName] [nvarchar](20) NOT NULL,
	[ThirdName] [nvarchar](20) NOT NULL,
	[LastName] [nvarchar](20) NOT NULL,
	[DateOfBirth] [date] NOT NULL,
	[Gender] [tinyint] NOT NULL,
	[Address] [nvarchar](500) NOT NULL,
	[Phone] [nvarchar](20) NOT NULL,
	[Email] [nvarchar](100) NOT NULL,
	[NationalityCountryID] [int] NOT NULL,
	[ImagePath] [nvarchar](500) NULL,
 CONSTRAINT [PK__People__AA2FFB85A4978BE8] PRIMARY KEY CLUSTERED 
(
	[PersonID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Applications]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Applications](
	[ApplicationID] [int] IDENTITY(1,1) NOT NULL,
	[ApplicantPersonID] [int] NOT NULL,
	[ApplicationDate] [datetime] NOT NULL,
	[ApplicationTypeID] [int] NOT NULL,
	[ApplicationStatus] [tinyint] NOT NULL,
	[LastStatusDate] [datetime] NOT NULL,
	[PaidFees] [smallmoney] NOT NULL,
	[CreatedByUserID] [int] NOT NULL,
	[OriginalApplicationID] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[ApplicationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LicenseClasses]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LicenseClasses](
	[LicenseClassID] [int] IDENTITY(1,1) NOT NULL,
	[ClassName] [nvarchar](50) NOT NULL,
	[ClassDescription] [nvarchar](400) NOT NULL,
	[MinimumAllowedAge] [tinyint] NOT NULL,
	[DefaultValidityLength] [tinyint] NOT NULL,
	[ClassFees] [smallmoney] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[LicenseClassID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LocalDrivingLicenseApplications]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LocalDrivingLicenseApplications](
	[LocalDrivingLicenseApplicationID] [int] IDENTITY(1,1) NOT NULL,
	[ApplicationID] [int] NOT NULL,
	[LicenseClassID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[LocalDrivingLicenseApplicationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Object:  Table [dbo].[Drivers]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Drivers](
	[DriverID] [int] IDENTITY(1,1) NOT NULL,
	[PersonID] [int] NOT NULL,
	[CreatedByUserID] [int] NOT NULL,
	[CreatedDate] [smalldatetime] NOT NULL,
 CONSTRAINT [PK__Drivers__F1B1CD244B241F52] PRIMARY KEY CLUSTERED 
(
	[DriverID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DetainedLicenses]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DetainedLicenses](
	[DetainID] [int] IDENTITY(1,1) NOT NULL,
	[LicenseID] [int] NOT NULL,
	[DetainDate] [datetime] NOT NULL,
	[FineFees] [smallmoney] NOT NULL,
	[CreatedByUserID] [int] NOT NULL,
	[IsReleased] [bit] NOT NULL,
	[ReleaseDate] [datetime] NULL,
	[ReleasedByUserID] [int] NULL,
	[ReleaseApplicationID] [int] NULL,
 CONSTRAINT [PK__Detained__13D83D5F6AD85447] PRIMARY KEY CLUSTERED 
(
	[DetainID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Licenses]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Licenses](
	[LicenseID] [int] IDENTITY(1,1) NOT NULL,
	[ApplicationID] [int] NOT NULL,
	[DriverID] [int] NOT NULL,
	[LicenseClassID] [int] NOT NULL,
	[IssueDate] [datetime] NOT NULL,
	[ExpirationDate] [datetime] NOT NULL,
	[Notes] [nvarchar](500) NULL,
	[PaidFees] [smallmoney] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[IssueReason] [tinyint] NOT NULL,
	[CreatedByUserID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[LicenseID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO



/****** Object:  Table [dbo].[TestTypes]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TestTypes](
	[TestTypeID] [int] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](100) NOT NULL,
	[Description] [nvarchar](400) NOT NULL,
	[Fees] [smallmoney] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[TestTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


/****** Object:  Table [dbo].[ApplicationTypes]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ApplicationTypes](
	[ApplicationTypeID] [int] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](100) NOT NULL,
	[Fees] [smallmoney] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ApplicationTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Countries]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Countries](
	[CountryID] [int] IDENTITY(1,1) NOT NULL,
	[CountryName] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[CountryID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[InternationalLicenses]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[InternationalLicenses](
	[InternationalLicenseID] [int] IDENTITY(1,1) NOT NULL,
	[ApplicationID] [int] NOT NULL,
	[DriverID] [int] NOT NULL,
	[IssuedUsingLocalLicenseID] [int] NOT NULL,
	[IssueDate] [datetime] NOT NULL,
	[ExpirationDate] [datetime] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[IssueReason] [tinyint] NULL,
	[CreatedByUserID] [int] NOT NULL,
 CONSTRAINT [PK__Internat__E1C45654D084BBD6] PRIMARY KEY CLUSTERED 
(
	[InternationalLicenseID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[PersonID] [int] NOT NULL,
	[UserName] [nvarchar](20) NOT NULL,
	[Password] [nvarchar](30) NOT NULL,
	[IsActive] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Applications] ON 

INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (1, 3, CAST(N'2026-12-02T16:57:24.793' AS DateTime), 1, 1, CAST(N'2026-12-02T16:57:24.793' AS DateTime), 15.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (2, 3, CAST(N'2026-12-02T16:57:37.143' AS DateTime), 1, 1, CAST(N'2026-12-02T16:57:37.143' AS DateTime), 15.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (3, 3, CAST(N'2026-12-02T17:02:26.853' AS DateTime), 1, 1, CAST(N'2026-12-02T17:02:28.627' AS DateTime), 15.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (5, 3, CAST(N'2026-12-02T17:23:57.520' AS DateTime), 1, 3, CAST(N'2026-12-06T13:39:47.613' AS DateTime), 15.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (6, 3, CAST(N'2026-12-05T14:18:21.717' AS DateTime), 7, 3, CAST(N'2026-12-05T14:18:21.717' AS DateTime), 50.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (7, 3, CAST(N'2026-12-05T14:30:34.977' AS DateTime), 7, 3, CAST(N'2026-12-05T14:30:34.977' AS DateTime), 50.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (8, 3, CAST(N'2026-12-05T14:33:04.490' AS DateTime), 7, 3, CAST(N'2026-12-05T14:33:04.490' AS DateTime), 50.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (9, 3, CAST(N'2026-12-05T14:42:36.573' AS DateTime), 7, 3, CAST(N'2026-12-05T14:42:36.573' AS DateTime), 50.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (10, 3, CAST(N'2026-12-05T14:46:02.060' AS DateTime), 1, 1, CAST(N'2026-12-05T14:46:02.060' AS DateTime), 15.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (11, 3, CAST(N'2026-12-05T15:16:52.720' AS DateTime), 7, 3, CAST(N'2026-12-05T15:16:52.720' AS DateTime), 50.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (12, 3, CAST(N'2026-12-05T17:56:47.690' AS DateTime), 7, 3, CAST(N'2026-12-05T17:56:47.690' AS DateTime), 50.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (13, 1, CAST(N'2026-12-06T18:40:15.473' AS DateTime), 1, 2, CAST(N'2026-12-06T19:01:36.130' AS DateTime), 15.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (14, 1, CAST(N'2026-12-08T12:30:52.447' AS DateTime), 6, 3, CAST(N'2026-12-08T12:30:52.447' AS DateTime), 50.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (15, 1, CAST(N'2026-12-08T12:42:28.483' AS DateTime), 6, 3, CAST(N'2026-12-08T12:42:28.483' AS DateTime), 50.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (16, 1, CAST(N'2026-12-08T12:44:55.843' AS DateTime), 6, 3, CAST(N'2026-12-08T12:44:55.843' AS DateTime), 50.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (17, 1, CAST(N'2026-12-08T12:49:00.890' AS DateTime), 6, 3, CAST(N'2026-12-08T12:49:00.890' AS DateTime), 50.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (18, 1, CAST(N'2026-12-09T14:32:47.217' AS DateTime), 2, 3, CAST(N'2026-12-09T14:32:47.217' AS DateTime), 8.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (19, 1, CAST(N'2026-12-09T14:43:02.877' AS DateTime), 2, 3, CAST(N'2026-12-09T14:43:04.623' AS DateTime), 8.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (20, 1, CAST(N'2026-12-09T14:49:19.763' AS DateTime), 2, 3, CAST(N'2026-12-09T14:49:19.763' AS DateTime), 8.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (21, 1, CAST(N'2026-12-09T16:03:58.893' AS DateTime), 2, 3, CAST(N'2026-12-09T16:03:58.893' AS DateTime), 8.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (22, 1, CAST(N'2026-12-09T16:10:07.910' AS DateTime), 2, 3, CAST(N'2026-12-09T16:10:07.910' AS DateTime), 8.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (23, 3, CAST(N'2026-12-09T17:43:04.563' AS DateTime), 4, 3, CAST(N'2026-12-09T17:43:04.563' AS DateTime), 5.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (24, 3, CAST(N'2026-12-09T17:44:03.910' AS DateTime), 3, 3, CAST(N'2026-12-09T17:44:03.910' AS DateTime), 10.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (25, 1, CAST(N'2026-12-10T17:28:32.150' AS DateTime), 5, 3, CAST(N'2026-12-10T17:28:32.150' AS DateTime), 15.0000, 5, NULL)
INSERT [dbo].[Applications] ([ApplicationID], [ApplicantPersonID], [ApplicationDate], [ApplicationTypeID], [ApplicationStatus], [LastStatusDate], [PaidFees], [CreatedByUserID], [OriginalApplicationID]) VALUES (29, 1, CAST(N'2026-12-10T17:44:34.567' AS DateTime), 5, 3, CAST(N'2026-12-10T17:44:34.567' AS DateTime), 15.0000, 5, NULL)
SET IDENTITY_INSERT [dbo].[Applications] OFF
GO
SET IDENTITY_INSERT [dbo].[ApplicationTypes] ON 

INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [Title], [Fees]) VALUES (1, N'New Local Driving License Service', 15.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [Title], [Fees]) VALUES (2, N'Renew Driving License Service', 8.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [Title], [Fees]) VALUES (3, N'Replacement for a Lost Driving License', 10.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [Title], [Fees]) VALUES (4, N'Replacement for a Damaged Driving License', 5.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [Title], [Fees]) VALUES (5, N'Release Detained Driving License', 15.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [Title], [Fees]) VALUES (6, N'New International License', 50.0000)
INSERT [dbo].[ApplicationTypes] ([ApplicationTypeID], [Title], [Fees]) VALUES (7, N'Retake Test', 50.0000)
SET IDENTITY_INSERT [dbo].[ApplicationTypes] OFF
GO
SET IDENTITY_INSERT [dbo].[Countries] ON 

INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (1, N'Afghanistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (2, N'Albania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (3, N'Algeria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (4, N'Andorra')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (5, N'Angola')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (6, N'Antigua and Barbuda')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (7, N'Argentina')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (8, N'Armenia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (9, N'Australia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (10, N'Austria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (11, N'Azerbaijan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (12, N'Bahamas')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (13, N'Bahrain')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (14, N'Bangladesh')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (15, N'Barbados')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (16, N'Belarus')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (17, N'Belgium')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (18, N'Belize')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (19, N'Benin')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (20, N'Bhutan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (21, N'Bolivia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (22, N'Bosnia and Herzegovina')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (23, N'Botswana')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (24, N'Brazil')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (25, N'Brunei')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (26, N'Bulgaria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (27, N'Burkina Faso')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (28, N'Burundi')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (29, N'Cabo Verde')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (30, N'Cambodia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (31, N'Cameroon')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (32, N'Canada')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (33, N'Central African Republic')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (34, N'Chad')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (35, N'Chile')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (36, N'China')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (37, N'Colombia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (38, N'Comoros')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (39, N'Congo')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (40, N'Costa Rica')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (41, N'Croatia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (42, N'Cuba')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (43, N'Cyprus')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (44, N'Czechia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (45, N'Democratic Republic of the Congo')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (46, N'Denmark')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (47, N'Djibouti')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (48, N'Dominica')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (49, N'Dominican Republic')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (50, N'Ecuador')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (51, N'Egypt')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (52, N'El Salvador')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (53, N'Equatorial Guinea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (54, N'Eritrea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (55, N'Estonia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (56, N'Eswatini')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (57, N'Ethiopia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (58, N'Fiji')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (59, N'Finland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (60, N'France')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (61, N'Gabon')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (62, N'Gambia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (63, N'Georgia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (64, N'Germany')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (65, N'Ghana')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (66, N'Greece')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (67, N'Grenada')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (68, N'Guatemala')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (69, N'Guinea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (70, N'Guinea-Bissau')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (71, N'Guyana')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (72, N'Haiti')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (73, N'Honduras')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (74, N'Hungary')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (75, N'Iceland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (76, N'India')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (77, N'Indonesia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (78, N'Iran')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (79, N'Iraq')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (80, N'Ireland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (81, N'Italy')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (82, N'Jamaica')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (83, N'Japan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (84, N'Jordan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (85, N'Kazakhstan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (86, N'Kenya')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (87, N'Kiribati')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (88, N'Kuwait')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (89, N'Kyrgyzstan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (90, N'Laos')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (91, N'Latvia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (92, N'Lebanon')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (93, N'Lesotho')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (94, N'Liberia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (95, N'Libya')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (96, N'Liechtenstein')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (97, N'Lithuania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (98, N'Luxembourg')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (99, N'Madagascar')
GO
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (100, N'Malawi')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (101, N'Malaysia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (102, N'Maldives')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (103, N'Mali')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (104, N'Malta')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (105, N'Marshall Islands')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (106, N'Mauritania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (107, N'Mauritius')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (108, N'Mexico')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (109, N'Micronesia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (110, N'Moldova')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (111, N'Monaco')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (112, N'Mongolia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (113, N'Montenegro')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (114, N'Morocco')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (115, N'Mozambique')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (116, N'Myanmar')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (117, N'Namibia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (118, N'Nauru')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (119, N'Nepal')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (120, N'Netherlands')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (121, N'New Zealand')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (122, N'Nicaragua')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (123, N'Niger')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (124, N'Nigeria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (125, N'North Korea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (126, N'North Macedonia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (127, N'Norway')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (128, N'Oman')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (129, N'Pakistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (130, N'Palau')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (131, N'Palestine')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (132, N'Panama')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (133, N'Papua New Guinea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (134, N'Paraguay')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (135, N'Peru')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (136, N'Philippines')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (137, N'Poland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (138, N'Portugal')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (139, N'Qatar')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (140, N'Romania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (141, N'Russia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (142, N'Rwanda')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (143, N'Saint Kitts and Nevis')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (144, N'Saint Lucia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (145, N'Saint Vincent and the Grenadines')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (146, N'Samoa')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (147, N'San Marino')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (148, N'Sao Tome and Principe')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (149, N'Saudi Arabia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (150, N'Senegal')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (151, N'Serbia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (152, N'Seychelles')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (153, N'Sierra Leone')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (154, N'Singapore')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (155, N'Slovakia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (156, N'Slovenia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (157, N'Solomon Islands')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (158, N'Somalia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (159, N'South Africa')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (160, N'South Korea')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (161, N'South Sudan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (162, N'Spain')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (163, N'Sri Lanka')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (164, N'Sudan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (165, N'Suriname')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (166, N'Sweden')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (167, N'Switzerland')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (168, N'Syria')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (169, N'Tajikistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (170, N'Tanzania')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (171, N'Thailand')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (172, N'Timor-Leste')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (173, N'Togo')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (174, N'Tonga')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (175, N'Trinidad and Tobago')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (176, N'Tunisia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (177, N'Turkey')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (178, N'Turkmenistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (179, N'Tuvalu')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (180, N'Uganda')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (181, N'Ukraine')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (182, N'United Arab Emirates')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (183, N'United Kingdom')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (184, N'United States')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (185, N'Uruguay')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (186, N'Uzbekistan')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (187, N'Vanuatu')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (188, N'Vatican City')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (189, N'Venezuela')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (190, N'Vietnam')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (191, N'Yemen')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (192, N'Zambia')
INSERT [dbo].[Countries] ([CountryID], [CountryName]) VALUES (193, N'Zimbabwe')
SET IDENTITY_INSERT [dbo].[Countries] OFF
GO
SET IDENTITY_INSERT [dbo].[DetainedLicenses] ON 

INSERT [dbo].[DetainedLicenses] ([DetainID], [LicenseID], [DetainDate], [FineFees], [CreatedByUserID], [IsReleased], [ReleaseDate], [ReleasedByUserID], [ReleaseApplicationID]) VALUES (1, 6, CAST(N'2026-12-10T17:21:58.360' AS DateTime), 110.0000, 5, 1, CAST(N'2026-12-10T17:28:32.250' AS DateTime), 5, 25)
INSERT [dbo].[DetainedLicenses] ([DetainID], [LicenseID], [DetainDate], [FineFees], [CreatedByUserID], [IsReleased], [ReleaseDate], [ReleasedByUserID], [ReleaseApplicationID]) VALUES (2, 6, CAST(N'2026-12-10T17:38:22.597' AS DateTime), 100.0000, 5, 1, CAST(N'2026-12-10T17:44:34.657' AS DateTime), 5, 29)
INSERT [dbo].[DetainedLicenses] ([DetainID], [LicenseID], [DetainDate], [FineFees], [CreatedByUserID], [IsReleased], [ReleaseDate], [ReleasedByUserID], [ReleaseApplicationID]) VALUES (3, 7, CAST(N'2026-12-11T16:41:01.563' AS DateTime), 50.0000, 5, 0, NULL, NULL, NULL)
SET IDENTITY_INSERT [dbo].[DetainedLicenses] OFF
GO
SET IDENTITY_INSERT [dbo].[Drivers] ON 

INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (1, 3, 5, CAST(N'2026-12-06T13:29:00' AS SmallDateTime))
INSERT [dbo].[Drivers] ([DriverID], [PersonID], [CreatedByUserID], [CreatedDate]) VALUES (2, 1, 5, CAST(N'2026-12-06T18:59:00' AS SmallDateTime))
SET IDENTITY_INSERT [dbo].[Drivers] OFF
GO
SET IDENTITY_INSERT [dbo].[InternationalLicenses] ON 

INSERT [dbo].[InternationalLicenses] ([InternationalLicenseID], [ApplicationID], [DriverID], [IssuedUsingLocalLicenseID], [IssueDate], [ExpirationDate], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (1, 17, 2, 2, CAST(N'2026-12-08T12:49:00.910' AS DateTime), CAST(N'2027-12-08T12:49:00.910' AS DateTime), 1, NULL, 5)
SET IDENTITY_INSERT [dbo].[InternationalLicenses] OFF
GO
SET IDENTITY_INSERT [dbo].[LicenseClasses] ON 

INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (1, N'Class 1 - Small Motorcycle', N'It allows the driver to drive small motorcycles. This is the most basic license class.', 18, 5, 15.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (2, N'Class 2 - Heavy Motorcycle License', N'Similar to Class 1 but allows the driver to drive heavy and large motorcycles.', 21, 5, 30.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (3, N'Class 3 - Ordinary driving license', N'It allows the driver to drive ordinary cars (private cars).', 18, 10, 20.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (4, N'Class 4 - Commercial', N'It allows the driver to drive commercial vehicles such as taxis and delivery vehicles.', 21, 10, 200.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (5, N'Class 5 - Agricultural', N'It allows the driver to drive agricultural vehicles such as tractors and farm machinery.', 21, 10, 50.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (6, N'Class 6 - Small and medium bus', N'It allows the driver to operate small and medium-sized buses.', 21, 10, 250.0000)
INSERT [dbo].[LicenseClasses] ([LicenseClassID], [ClassName], [ClassDescription], [MinimumAllowedAge], [DefaultValidityLength], [ClassFees]) VALUES (7, N'Class 7 - Truck and heavy vehicle', N'It allows the driver to drive trucks and heavy vehicles.', 21, 10, 300.0000)
SET IDENTITY_INSERT [dbo].[LicenseClasses] OFF
GO
SET IDENTITY_INSERT [dbo].[Licenses] ON 

INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClassID], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (1, 5, 1, 2, CAST(N'2026-12-06T13:39:47.577' AS DateTime), CAST(N'2031-12-06T13:39:47.577' AS DateTime), N'New License', 30.0000, 0, 1, 5)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClassID], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (2, 13, 2, 3, CAST(N'2026-05-06T18:58:45.277' AS DateTime), CAST(N'2026-12-06T18:58:45.277' AS DateTime), NULL, 20.0000, 0, 1, 5)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClassID], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (5, 20, 2, 3, CAST(N'2026-12-07T14:49:19.793' AS DateTime), CAST(N'2026-12-08T14:49:19.793' AS DateTime), N'Renew License', 20.0000, 0, 2, 5)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClassID], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (6, 21, 2, 3, CAST(N'2026-12-07T16:03:59.117' AS DateTime), CAST(N'2026-12-08T16:03:59.117' AS DateTime), N'Test 2 Renew License', 20.0000, 0, 2, 5)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClassID], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (7, 22, 2, 3, CAST(N'2026-12-09T16:10:07.963' AS DateTime), CAST(N'2036-12-09T16:10:07.963' AS DateTime), N'Test 3 Renew License', 20.0000, 1, 2, 5)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClassID], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (8, 23, 1, 2, CAST(N'2026-12-09T17:43:04.997' AS DateTime), CAST(N'2031-12-06T13:39:47.577' AS DateTime), N'New License', 0.0000, 0, 3, 5)
INSERT [dbo].[Licenses] ([LicenseID], [ApplicationID], [DriverID], [LicenseClassID], [IssueDate], [ExpirationDate], [Notes], [PaidFees], [IsActive], [IssueReason], [CreatedByUserID]) VALUES (9, 24, 1, 2, CAST(N'2026-12-09T17:44:04.097' AS DateTime), CAST(N'2031-12-06T13:39:47.577' AS DateTime), N'New License', 0.0000, 1, 4, 5)
SET IDENTITY_INSERT [dbo].[Licenses] OFF
GO
SET IDENTITY_INSERT [dbo].[LocalDrivingLicenseApplications] ON 

INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (2, 5, 2)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (3, 10, 3)
INSERT [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID], [ApplicationID], [LicenseClassID]) VALUES (4, 13, 3)
SET IDENTITY_INSERT [dbo].[LocalDrivingLicenseApplications] OFF
GO
SET IDENTITY_INSERT [dbo].[People] ON 

INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (1, N'N001', N'Mahmoud', N'Abdelhady', N'Mahmoud', N'Abdelhady', CAST(N'2008-12-08' AS Date), 0, N'Cairo - New Cairo', N'01256332248', N'mAbdelhady@example.com', 51, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (2, N'N002', N'Nagy', N'Khaled', N'Mohamed', N'Khaled', CAST(N'2000-01-01' AS Date), 0, N'Cairo - Nasr City', N'01234927578', N'NagyKhaled@example.com', 51, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (3, N'N101', N'Ahmed', N'Mohamed', N'Ali', N'Alhasan', CAST(N'1990-03-15' AS Date), 0, N'Cairo - Nasr City - Mostafa El-Nahas St. 12', N'01001112220', N'ahmed.alhasan@example.com', 51, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (4, N'N102', N'Mahmoud', N'Ibrahim', N'Khaled', N'Alsayed', CAST(N'1988-07-22' AS Date), 0, N'Giza - Dokki - Tahrir St. 45', N'0111222333', N'mahmoud.alsayed@example.com', 51, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (5, N'N103', N'Omar', N'Youssef', N'Hussein', N'Almasry', CAST(N'1995-11-05' AS Date), 0, N'Alexandria - Smouha - Fawzy Moaz St. 8', N'0122333444', N'omar.almasry@example.com', 51, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (6, N'N104', N'Fatima', N'Ahmed', N'Abdullah', N'Alsherif', CAST(N'1992-01-30' AS Date), 1, N'Mansoura - El-Gomhoria St. 23', N'0155444555', N'fatima.alsherif@example.com', 51, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (7, N'N105', N'Mariam', N'Saeed', N'Mostafa', N'Alnaggar', CAST(N'1998-09-12' AS Date), 1, N'Tanta - El-Bahr St. 17', N'0100555666', N'mariam.alnaggar@example.com', 51, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (8, N'N106', N'Zainab', N'Adel', N'Hamed', N'Alshafei', CAST(N'1993-05-18' AS Date), 1, N'Assiut - El-Gomhoria St. 31', N'0111666777', N'zainab.alshafei@example.com', 51, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (9, N'N107', N'Khaled', N'Abdelrahman', N'Sami', N'Alfeky', CAST(N'1985-12-02' AS Date), 0, N'Zagazig - El-Khulafa El-Rashidin St. 5', N'0122777888', N'khaled.alfeky@example.com', 51, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (10, N'N108', N'Youssef', N'Tarek', N'Maher', N'Albadawy', CAST(N'2000-04-27' AS Date), 0, N'Port Said - El-Sharq - 23 July St. 14', N'0155888999', N'youssef.albadawy@example.com', 51, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (11, N'N109', N'Sara', N'Hossam', N'Ramadan', N'Alattar', CAST(N'1996-08-09' AS Date), 1, N'Suez - El-Arbaeen - El-Geish St. 9', N'0100999000', N'sara.alattar@example.com', 51, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (26, N'N0226', N'Ahmed', N'Mohamed', N'Khaled', N'Ibrahim', CAST(N'2008-11-24' AS Date), 0, N'testtest', N'01233646469', N'Ahmed@eg.com', 51, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (31, N'Test', N'Test', N'Test', N'Test', N'Test', CAST(N'2008-11-27' AS Date), 0, N'Test', N'01233464664', N'Test@example.com', 51, NULL)
INSERT [dbo].[People] ([PersonID], [NationalNo], [FirstName], [SecondName], [ThirdName], [LastName], [DateOfBirth], [Gender], [Address], [Phone], [Email], [NationalityCountryID], [ImagePath]) VALUES (32, N'N10026', N'Ahmed', N'Mohamed', N'Khaled', N'Ibrahim', CAST(N'1998-11-28' AS Date), 0, N'Cairo - new cairo', N'01123434664', N'Ahmed@eg.com', 51, NULL)
SET IDENTITY_INSERT [dbo].[People] OFF
GO
SET IDENTITY_INSERT [dbo].[TestAppointments] ON 

INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (1, 1, 2, CAST(N'2026-12-11T14:15:55.000' AS DateTime), 10.0000, 5, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (2, 1, 2, CAST(N'2026-12-12T14:18:11.000' AS DateTime), 10.0000, 5, 1, 6)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (3, 2, 2, CAST(N'2026-12-13T14:20:18.000' AS DateTime), 20.0000, 5, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (4, 3, 2, CAST(N'2026-12-15T14:21:26.000' AS DateTime), 35.0000, 5, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (5, 3, 2, CAST(N'2026-12-17T14:30:25.000' AS DateTime), 50.0000, 5, 1, 7)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (6, 3, 2, CAST(N'2026-12-19T14:32:55.000' AS DateTime), 85.0000, 5, 1, 8)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (7, 3, 2, CAST(N'2026-12-20T14:42:20.000' AS DateTime), 85.0000, 5, 1, 9)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (8, 1, 3, CAST(N'2026-12-05T15:04:19.037' AS DateTime), 10.0000, 5, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (9, 1, 3, CAST(N'2026-12-05T15:16:46.447' AS DateTime), 60.0000, 5, 1, 11)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (10, 1, 3, CAST(N'2026-12-06T17:56:06.000' AS DateTime), 60.0000, 5, 1, 12)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (11, 1, 4, CAST(N'2026-12-06T18:53:23.297' AS DateTime), 10.0000, 5, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (12, 2, 4, CAST(N'2026-12-06T18:56:31.327' AS DateTime), 20.0000, 5, 1, NULL)
INSERT [dbo].[TestAppointments] ([TestAppointmentID], [TestTypeID], [LocalDrivingLicenseApplicationID], [AppointmentDate], [PaidFees], [CreatedByUserID], [IsLocked], [RetakeTestApplicationID]) VALUES (13, 3, 4, CAST(N'2026-12-06T18:56:47.113' AS DateTime), 35.0000, 5, 1, NULL)
SET IDENTITY_INSERT [dbo].[TestAppointments] OFF
GO
SET IDENTITY_INSERT [dbo].[Tests] ON 

INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (1, 1, 0, NULL, 5)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (2, 2, 1, NULL, 5)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (3, 3, 1, N'good', 5)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (4, 4, 0, NULL, 5)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (5, 5, 0, NULL, 5)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (6, 6, 0, NULL, 5)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (7, 7, 1, NULL, 5)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (8, 8, 0, NULL, 5)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (9, 9, 0, N'Fail because ....', 5)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (10, 10, 1, N'very good', 5)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (11, 11, 1, N'gooood!', 5)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (12, 12, 1, NULL, 5)
INSERT [dbo].[Tests] ([TestID], [TestAppointmentID], [TestResult], [Notes], [CreatedByUserID]) VALUES (13, 13, 1, NULL, 5)
SET IDENTITY_INSERT [dbo].[Tests] OFF
GO
SET IDENTITY_INSERT [dbo].[TestTypes] ON 

INSERT [dbo].[TestTypes] ([TestTypeID], [Title], [Description], [Fees]) VALUES (1, N'Vision Test', N'This assesses the applicant''s visual acuity to ensure they can see clearly enough to drive safely.', 10.0000)
INSERT [dbo].[TestTypes] ([TestTypeID], [Title], [Description], [Fees]) VALUES (2, N'Written (Theory) Test', N'This test assesses the applicant''s knowledge of traffic rules, road signs, and safe driving practices.', 20.0000)
INSERT [dbo].[TestTypes] ([TestTypeID], [Title], [Description], [Fees]) VALUES (3, N'Practical (Street) Test', N'This test evaluates the applicant''s driving skills and ability to operate a vehicle safely in real traffic conditions.', 35.0000)
SET IDENTITY_INSERT [dbo].[TestTypes] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON 

INSERT [dbo].[Users] ([UserID], [PersonID], [UserName], [Password], [IsActive]) VALUES (4, 4, N'admin', N'admin', 1)
INSERT [dbo].[Users] ([UserID], [PersonID], [UserName], [Password], [IsActive]) VALUES (5, 1, N'action', N'123456', 1)
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
/****** Object:  Index [UQ__Detained__B595799BE62C410C]    Script Date: 12/12/2026 3:00:55 PM ******/
ALTER TABLE [dbo].[DetainedLicenses] ADD  CONSTRAINT [UQ__Detained__B595799BE62C410C] UNIQUE NONCLUSTERED 
(
	[ReleaseApplicationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [UQ__Drivers__AA2FFB84DA81229C]    Script Date: 12/12/2026 3:00:55 PM ******/
ALTER TABLE [dbo].[Drivers] ADD  CONSTRAINT [UQ__Drivers__AA2FFB84DA81229C] UNIQUE NONCLUSTERED 
(
	[PersonID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [UQ__Internat__F1B1CD25B5FF2D0F]    Script Date: 12/12/2026 3:00:55 PM ******/
ALTER TABLE [dbo].[InternationalLicenses] ADD  CONSTRAINT [UQ__Internat__F1B1CD25B5FF2D0F] UNIQUE NONCLUSTERED 
(
	[DriverID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
/****** Object:  Index [UQ__LocalDri__C93A4F78E7EBB290]    Script Date: 12/12/2026 3:00:55 PM ******/
ALTER TABLE [dbo].[LocalDrivingLicenseApplications] ADD UNIQUE NONCLUSTERED 
(
	[ApplicationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__People__E9AA1A659EA4FDE0]    Script Date: 12/12/2026 3:00:55 PM ******/
ALTER TABLE [dbo].[People] ADD  CONSTRAINT [UQ__People__E9AA1A659EA4FDE0] UNIQUE NONCLUSTERED 
(
	[NationalNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UQ__Users__C9F28456AE6E243B]    Script Date: 12/12/2026 3:00:55 PM ******/
ALTER TABLE [dbo].[Users] ADD UNIQUE NONCLUSTERED 
(
	[UserName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Applications]  WITH CHECK ADD  CONSTRAINT [FK__Applicati__Appli__60A75C0F] FOREIGN KEY([ApplicantPersonID])
REFERENCES [dbo].[People] ([PersonID])
GO
ALTER TABLE [dbo].[Applications] CHECK CONSTRAINT [FK__Applicati__Appli__60A75C0F]
GO
ALTER TABLE [dbo].[Applications]  WITH CHECK ADD FOREIGN KEY([ApplicationTypeID])
REFERENCES [dbo].[ApplicationTypes] ([ApplicationTypeID])
GO
ALTER TABLE [dbo].[Applications]  WITH CHECK ADD FOREIGN KEY([CreatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Applications]  WITH CHECK ADD FOREIGN KEY([OriginalApplicationID])
REFERENCES [dbo].[Applications] ([ApplicationID])
GO
ALTER TABLE [dbo].[DetainedLicenses]  WITH CHECK ADD  CONSTRAINT [FK__DetainedL__Creat__7E37BEF6] FOREIGN KEY([CreatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[DetainedLicenses] CHECK CONSTRAINT [FK__DetainedL__Creat__7E37BEF6]
GO
ALTER TABLE [dbo].[DetainedLicenses]  WITH CHECK ADD  CONSTRAINT [FK__DetainedL__Licen__7D439ABD] FOREIGN KEY([LicenseID])
REFERENCES [dbo].[Licenses] ([LicenseID])
GO
ALTER TABLE [dbo].[DetainedLicenses] CHECK CONSTRAINT [FK__DetainedL__Licen__7D439ABD]
GO
ALTER TABLE [dbo].[DetainedLicenses]  WITH CHECK ADD  CONSTRAINT [FK__DetainedL__Relea__00200768] FOREIGN KEY([ReleaseApplicationID])
REFERENCES [dbo].[Applications] ([ApplicationID])
GO
ALTER TABLE [dbo].[DetainedLicenses] CHECK CONSTRAINT [FK__DetainedL__Relea__00200768]
GO
ALTER TABLE [dbo].[DetainedLicenses]  WITH CHECK ADD  CONSTRAINT [FK__DetainedL__Relea__7F2BE32F] FOREIGN KEY([ReleasedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[DetainedLicenses] CHECK CONSTRAINT [FK__DetainedL__Relea__7F2BE32F]
GO
ALTER TABLE [dbo].[Drivers]  WITH CHECK ADD  CONSTRAINT [FK__Drivers__Created__5DCAEF64] FOREIGN KEY([CreatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Drivers] CHECK CONSTRAINT [FK__Drivers__Created__5DCAEF64]
GO
ALTER TABLE [dbo].[Drivers]  WITH CHECK ADD  CONSTRAINT [FK__Drivers__PersonI__5CD6CB2B] FOREIGN KEY([PersonID])
REFERENCES [dbo].[People] ([PersonID])
GO
ALTER TABLE [dbo].[Drivers] CHECK CONSTRAINT [FK__Drivers__PersonI__5CD6CB2B]
GO
ALTER TABLE [dbo].[InternationalLicenses]  WITH CHECK ADD  CONSTRAINT [FK__Internati__Appli__76969D2E] FOREIGN KEY([ApplicationID])
REFERENCES [dbo].[Applications] ([ApplicationID])
GO
ALTER TABLE [dbo].[InternationalLicenses] CHECK CONSTRAINT [FK__Internati__Appli__76969D2E]
GO
ALTER TABLE [dbo].[InternationalLicenses]  WITH CHECK ADD  CONSTRAINT [FK__Internati__Creat__797309D9] FOREIGN KEY([CreatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[InternationalLicenses] CHECK CONSTRAINT [FK__Internati__Creat__797309D9]
GO
ALTER TABLE [dbo].[InternationalLicenses]  WITH CHECK ADD  CONSTRAINT [FK__Internati__Drive__778AC167] FOREIGN KEY([DriverID])
REFERENCES [dbo].[Drivers] ([DriverID])
GO
ALTER TABLE [dbo].[InternationalLicenses] CHECK CONSTRAINT [FK__Internati__Drive__778AC167]
GO
ALTER TABLE [dbo].[InternationalLicenses]  WITH CHECK ADD  CONSTRAINT [FK__Internati__Issue__787EE5A0] FOREIGN KEY([IssuedUsingLocalLicenseID])
REFERENCES [dbo].[Licenses] ([LicenseID])
GO
ALTER TABLE [dbo].[InternationalLicenses] CHECK CONSTRAINT [FK__Internati__Issue__787EE5A0]
GO
ALTER TABLE [dbo].[Licenses]  WITH CHECK ADD FOREIGN KEY([ApplicationID])
REFERENCES [dbo].[Applications] ([ApplicationID])
GO
ALTER TABLE [dbo].[Licenses]  WITH CHECK ADD FOREIGN KEY([CreatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Licenses]  WITH CHECK ADD  CONSTRAINT [FK__Licenses__Driver__6A30C649] FOREIGN KEY([DriverID])
REFERENCES [dbo].[Drivers] ([DriverID])
GO
ALTER TABLE [dbo].[Licenses] CHECK CONSTRAINT [FK__Licenses__Driver__6A30C649]
GO
ALTER TABLE [dbo].[Licenses]  WITH CHECK ADD FOREIGN KEY([LicenseClassID])
REFERENCES [dbo].[LicenseClasses] ([LicenseClassID])
GO
ALTER TABLE [dbo].[LocalDrivingLicenseApplications]  WITH CHECK ADD FOREIGN KEY([ApplicationID])
REFERENCES [dbo].[Applications] ([ApplicationID])
GO
ALTER TABLE [dbo].[LocalDrivingLicenseApplications]  WITH CHECK ADD FOREIGN KEY([LicenseClassID])
REFERENCES [dbo].[LicenseClasses] ([LicenseClassID])
GO
ALTER TABLE [dbo].[People]  WITH CHECK ADD  CONSTRAINT [FK__People__National__534D60F1] FOREIGN KEY([NationalityCountryID])
REFERENCES [dbo].[Countries] ([CountryID])
GO
ALTER TABLE [dbo].[People] CHECK CONSTRAINT [FK__People__National__534D60F1]
GO
ALTER TABLE [dbo].[TestAppointments]  WITH CHECK ADD FOREIGN KEY([CreatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[TestAppointments]  WITH CHECK ADD FOREIGN KEY([LocalDrivingLicenseApplicationID])
REFERENCES [dbo].[LocalDrivingLicenseApplications] ([LocalDrivingLicenseApplicationID])
GO
ALTER TABLE [dbo].[TestAppointments]  WITH CHECK ADD FOREIGN KEY([RetakeTestApplicationID])
REFERENCES [dbo].[Applications] ([ApplicationID])
GO
ALTER TABLE [dbo].[TestAppointments]  WITH CHECK ADD FOREIGN KEY([TestTypeID])
REFERENCES [dbo].[TestTypes] ([TestTypeID])
GO
ALTER TABLE [dbo].[Tests]  WITH CHECK ADD FOREIGN KEY([CreatedByUserID])
REFERENCES [dbo].[Users] ([UserID])
GO
ALTER TABLE [dbo].[Tests]  WITH CHECK ADD FOREIGN KEY([TestAppointmentID])
REFERENCES [dbo].[TestAppointments] ([TestAppointmentID])
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FK__Users__PersonID__59063A47] FOREIGN KEY([PersonID])
REFERENCES [dbo].[People] ([PersonID])
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FK__Users__PersonID__59063A47]
GO
/****** Views ******/
/****** Object:  View [dbo].[LocalDrivingLicenseApplications_View]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[LocalDrivingLicenseApplications_View] AS  
SELECT        dbo.LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID, dbo.LicenseClasses.ClassName, dbo.People.NationalNo, dbo.People.FirstName + ' ' + dbo.People.SecondName + ' ' + ISNULL(dbo.People.ThirdName, '') 
                         + ' ' + dbo.People.LastName AS FullName, dbo.Applications.ApplicationDate,
                             (SELECT        COUNT(dbo.TestAppointments.TestTypeID) AS PassedTestCount
                               FROM            dbo.Tests INNER JOIN
                                                         dbo.TestAppointments ON dbo.Tests.TestAppointmentID = dbo.TestAppointments.TestAppointmentID
                               WHERE        (dbo.TestAppointments.LocalDrivingLicenseApplicationID = dbo.LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID) AND (dbo.Tests.TestResult = 1)) AS PassedTestCount, 
                         CASE WHEN Applications.ApplicationStatus = 1 THEN 'New' WHEN Applications.ApplicationStatus = 2 THEN 'Cancelled' WHEN Applications.ApplicationStatus = 3 THEN 'Completed' END AS Status
FROM            dbo.LocalDrivingLicenseApplications INNER JOIN
                         dbo.Applications ON dbo.LocalDrivingLicenseApplications.ApplicationID = dbo.Applications.ApplicationID INNER JOIN
                         dbo.LicenseClasses ON dbo.LocalDrivingLicenseApplications.LicenseClassID = dbo.LicenseClasses.LicenseClassID INNER JOIN
                         dbo.People ON dbo.Applications.ApplicantPersonID = dbo.People.PersonID
GO

/****** Object:  View [dbo].[DetainedLicenses_View]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[DetainedLicenses_View] AS  
SELECT        dbo.DetainedLicenses.DetainID, dbo.DetainedLicenses.LicenseID, dbo.DetainedLicenses.DetainDate, dbo.DetainedLicenses.IsReleased, dbo.DetainedLicenses.FineFees, dbo.DetainedLicenses.ReleaseDate, 
                         dbo.People.NationalNo, dbo.People.FirstName + ' ' + dbo.People.SecondName + ' ' + ISNULL(dbo.People.ThirdName, ' ') + ' ' + dbo.People.LastName AS FullName, dbo.DetainedLicenses.ReleaseApplicationID
FROM            dbo.People INNER JOIN
                         dbo.Drivers ON dbo.People.PersonID = dbo.Drivers.PersonID INNER JOIN
                         dbo.Licenses ON dbo.Drivers.DriverID = dbo.Licenses.DriverID RIGHT OUTER JOIN
                         dbo.DetainedLicenses ON dbo.Licenses.LicenseID = dbo.DetainedLicenses.LicenseID
GO

/****** Object:  View [dbo].[Drivers_View]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[Drivers_View] AS  
SELECT        dbo.Drivers.DriverID, dbo.Drivers.PersonID, dbo.People.NationalNo, dbo.People.FirstName + ' ' + dbo.People.SecondName + ' ' + ISNULL(dbo.People.ThirdName, '') + ' ' + dbo.People.LastName AS FullName, 
                         dbo.Drivers.CreatedDate,
                             (SELECT        COUNT(LicenseID) AS NumberOfActiveLicenses
                               FROM            dbo.Licenses
                               WHERE        (IsActive = 1) AND (DriverID = dbo.Drivers.DriverID)) AS NumberOfActiveLicenses
FROM            dbo.Drivers INNER JOIN
                         dbo.People ON dbo.Drivers.PersonID = dbo.People.PersonID
GO

/****** Object:  View [dbo].[LocalDrivingLicenseFullApplications_View]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[LocalDrivingLicenseFullApplications_View] AS  
SELECT        dbo.Applications.ApplicationID, dbo.Applications.ApplicantPersonID, dbo.Applications.ApplicationDate, dbo.Applications.ApplicationTypeID, dbo.Applications.ApplicationStatus, dbo.Applications.LastStatusDate, 
                         dbo.Applications.PaidFees, dbo.Applications.CreatedByUserID, dbo.LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID, dbo.LocalDrivingLicenseApplications.LicenseClassID
FROM            dbo.Applications INNER JOIN
                         dbo.LocalDrivingLicenseApplications ON dbo.Applications.ApplicationID = dbo.LocalDrivingLicenseApplications.ApplicationID
GO

/****** Object:  View [dbo].[TestAppointments_View]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[TestAppointments_View]
AS
SELECT        dbo.TestAppointments.TestAppointmentID, dbo.TestAppointments.LocalDrivingLicenseApplicationID, dbo.TestTypes.Title, dbo.LicenseClasses.ClassName, dbo.TestAppointments.AppointmentDate, 
                         dbo.TestAppointments.PaidFees, dbo.People.FirstName + ' ' + dbo.People.SecondName + ' ' + ISNULL(dbo.People.ThirdName, '') + ' ' + dbo.People.LastName AS FullName, dbo.TestAppointments.IsLocked
FROM            dbo.TestAppointments INNER JOIN
                         dbo.TestTypes ON dbo.TestAppointments.TestTypeID = dbo.TestTypes.TestTypeID INNER JOIN
                         dbo.LocalDrivingLicenseApplications ON dbo.TestAppointments.LocalDrivingLicenseApplicationID = dbo.LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID INNER JOIN
                         dbo.Applications ON dbo.LocalDrivingLicenseApplications.ApplicationID = dbo.Applications.ApplicationID INNER JOIN
                         dbo.People ON dbo.Applications.ApplicantPersonID = dbo.People.PersonID INNER JOIN
                         dbo.LicenseClasses ON dbo.LocalDrivingLicenseApplications.LicenseClassID = dbo.LicenseClasses.LicenseClassID
GO

/****** Object:  View [dbo].[Tests_View]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[Tests_View]
AS
SELECT        dbo.TestAppointments.TestAppointmentID, dbo.TestAppointments.TestTypeID, dbo.TestTypes.Title, dbo.Tests.TestID, dbo.Tests.TestResult, dbo.TestAppointments.IsLocked, dbo.TestAppointments.RetakeTestApplicationID
FROM            dbo.TestTypes INNER JOIN
                         dbo.TestAppointments ON dbo.TestTypes.TestTypeID = dbo.TestAppointments.TestTypeID INNER JOIN
                         dbo.Tests ON dbo.TestAppointments.TestAppointmentID = dbo.Tests.TestAppointmentID
GO

/****** Object:  StoredProcedure [dbo].[SP_GetDashboardStats]    Script Date: 12/12/2026 3:00:55 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetDashboardStats]
AS
BEGIN
    SELECT
        (SELECT COUNT(*) FROM People)        AS PeopleCount,
        (SELECT COUNT(*) FROM Users)         AS UsersCount,
        (SELECT COUNT(*) FROM Applications)  AS ApplicationsCount,
        (SELECT COUNT(*) FROM Drivers)       AS DriversCount,
        (SELECT (SELECT COUNT(*) FROM Licenses WHERE IsActive = 1) +
            (SELECT COUNT(*) FROM InternationalLicenses WHERE IsActive = 1)) AS ActiveLicenses,
        (SELECT COUNT(*) FROM DetainedLicenses WHERE IsReleased = 0) AS DetainedLicenses,
        (SELECT COUNT(*) FROM Applications WHERE ApplicationStatus = 1) AS StatusNewApplications,
        (SELECT COUNT(*) FROM Applications WHERE ApplicationStatus = 2) AS StatusCancelledApplications,
        (SELECT COUNT(*) FROM Applications WHERE ApplicationStatus = 3) AS StatusCompletedApplications,
        ISNULL(
        (SELECT
            SUM(CASE WHEN TestResult = 1 THEN 1 ELSE 0 END) * 100.0
            / NULLIF(COUNT(*), 0)
            FROM Tests_View
            WHERE TestTypeID = 1), 0) AS VisionPassPercentage,
        ISNULL(
        (SELECT
            SUM(CASE WHEN TestResult = 1 THEN 1 ELSE 0 END) * 100.0
            / NULLIF(COUNT(*), 0)
            FROM Tests_View
            WHERE TestTypeID = 2), 0) AS WrittenPassPercentage,
        ISNULL(
        (SELECT
            SUM(CASE WHEN TestResult = 1 THEN 1 ELSE 0 END) * 100.0
            / NULLIF(COUNT(*), 0)
            FROM Tests_View
            WHERE TestTypeID = 3), 0) AS StreetPassPercentage
END
GO
