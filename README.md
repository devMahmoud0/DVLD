# 🚗 DVLD – Driving & Vehicle License Department

A desktop application for managing driving license services: from registering people and managing system users, to handling license applications, tests, and licenses.

> ⚠️ **Project status: Work in progress.** Features are being added step by step. See the [Progress](#-progress) section for the latest updates.

---

## 🛠️ Tech Stack

> _Edit this list to match your project._

- **Language:** C#
- **Framework:** .NET Framework 4.8 (Windows Forms)
- **Database:** Microsoft SQL Server
- **Data Access:** ADO.NET
- **Architecture:** 3-Tier (Presentation → Business Logic → Data Access)

---

## ✨ Features

| Module | Description | Status |
|--------|-------------|--------|
| Login | Secure login with "Remember me" | ✅ Done |
| Main Screen | Collapsible sidebar navigation + top menu bar | ✅ Done |
| People Management | List, filter, add, edit, delete, and view person details | ✅ Done |
| Users Management | List, filter, add, edit, delete, view details, change password | ✅ Done |
| Account Settings | Current user info, change password, sign out | ✅ Done |
| User Menu (Avatar Dropdown) | Quick access to account settings and sign out | ✅ Done |
| Application Types | View the list of application types and update a type's title and fees | ✅ Done |
| Test Types | View the list of test types and update a type's title, description, and fees | ✅ Done |
| Local Driving License Applications | List, filter, add, show details, cancel, edit, and delete applications | ✅ Done |
| Test Appointments | Schedule Vision, Written, and Street tests in order, and record test results | ✅ Done |
| Issue License (First Time) | Issue a local driving license after passing all tests | ✅ Done |
| License Info & History | Show license info and view a person's local and international license history | ✅ Done |
| International License Applications | List applications, add a new application to issue an international license, and view person/license details and license history | ✅ Done |
| Renew License | Renew an expired local driving license (the license must be active) | ✅ Done |
| Replace License | Issue a replacement for a lost or damaged license | ✅ Done |
| Applications Dashboard | Statistics on the Applications page: totals for people, users, applications, drivers, active and detained licenses, applications by status, and test pass rate | 🚧 In progress (licenses per month and recent activity coming soon) |
| Manage Drivers | View and filter drivers, show person info, view license history, and issue an international license | ✅ Done |
| Detained Licenses List | View detained licenses with their release status, and open person details, license details, or license history | ✅ Done |
| Detain / Release License | Detain a license with fine fees and release a detained license | ✅ Done |

**Legend:** ✅ Done · 🚧 In progress · ⬜ Not started

---

## 📈 Progress

### Latest Update

**Completed:**
- **Detained Licenses List**
  - View the detained licenses (detain ID, license ID, detain date, release status, fine fees, release date, national no., full name, release application ID) with a record counter.
  - Filter the list.
  - Show person details, license details, or the person's license history.
- **Detain License Application:** find a license by ID, review its details, and detain it with fine fees.
- **Release Detained License Application:** find a detained license and release it, with application fees, fine fees, and total fees shown.
- **Manage Drivers**
  - View the list of drivers (driver ID, person ID, national no., full name, date, active licenses) with a record counter.
  - Filter the list.
  - Show a driver's person info and license history.
  - Issue an international license for a driver.
- **Applications Dashboard:** the Applications page now opens with a dashboard of statistics:
  - Totals for people, users, applications, drivers, active licenses, and detained licenses.
  - Applications by status (new, completed, cancelled).
  - Test pass rate for the Vision, Written, and Street tests.
- **UI improvements:** refreshed icons and layout in the top menus (Applications and Account Settings) and the main screen.
- **Validations:** added input validations across the application.

**In progress / next:**
- Dashboard: licenses issued per month and recent activity.

### Update 5

**Completed:**
- **Renew Local Driving License Application**
  - Find a license by ID and review its details.
  - Renew a license after it expires; the license must be **active** (inactive licenses cannot be renewed).
  - Shows the renewal application info (application fees, license fees, and total fees) with notes.
  - Show the licenses history and the new license info.
- **Replacement License Application**
  - Find a license by ID and review its details.
  - Issue a replacement for a **damaged** or **lost** license.
  - Show the licenses history and the new license info.

### Update 4

**Completed:**
- **International License Applications**
  - View the list of international license applications (international license ID, application ID, driver ID, local license ID, issue/expiration dates, active status) with a record counter.
  - Filter the list.
  - Add a new application to issue an international license: find the local license by ID, review its details, then issue. The applicant must hold an **active Class 3** local license.
  - Show the person's details and the license details after it is issued.
  - View a person's license history.

### Update 3

**Completed:**
- **Local Driving License Applications**
  - View the list of applications (class, applicant, date, passed tests, status) with a record counter.
  - Filter the list.
  - Add a new application through a two-step form (select/find or add a person → application info: license class, fees, created by).
  - Show application details, cancel, edit, and delete an application.
- **Test Appointments** (Vision, Written, and Street tests)
  - Schedule appointments for each test, with the date and fees shown.
  - A test cannot be scheduled until the previous test is passed.
  - Appointments list per test with add, edit, and take test.
  - Take Test screen to record the result (pass/fail) with notes.
- **Issue License (First Time):** once all tests are passed, a local driving license can be issued for the application.
- **Show License Info:** displays full license details (class, issue/expiration dates, issue reason, active/detained status, driver ID, and more).
- **Person License History:** view all licenses of a person, in separate local and international tabs, to track the history of issued licenses.

### Update 2

**Completed:**
- **Manage Application Types**
  - View the list of application types (ID, title, fees) with a record counter.
  - **Update Application Type:** edit the title and fees of the selected type.
- **Manage Test Types**
  - View the list of test types (ID, title, description, fees) with a record counter.
  - **Update Test Type:** edit the title, description, and fees of the selected type.

### Update 1

**Completed:**
- **Login screen** for system users, with a "Remember me" option.
- **Main screen** with a collapsible sidebar (Applications, People, Drivers, Users, Account Settings) and a top menu bar that changes per section.
- **Manage People**
  - View the full list of people with a record counter.
  - Filter the list.
  - Add a new person (names, national no., date of birth, gender, phone, email, country, address, and personal image).
  - Edit, delete, and show details of any person.
- **Manage Users**
  - View the list of users with their active status and a record counter.
  - Filter the list.
  - Add a new user through a two-step form (select/find or add a person → set login info).
  - Edit, delete, and show details of any user.
  - Change a user's password.
- **Account Settings**
  - **Current User Info:** shows the logged-in user's data.
  - **Change Password:** changes the current user's password.
  - **Sign Out:** logs out of the system.
- **User Menu (Avatar Dropdown):** clicking the current user's picture (top-right) shows a small card with the user's image, name, and username, plus shortcuts to **Account Settings** and **Sign Out**.

### Changelog

| Update | Changes |
|--------|---------|
| Latest Update | Added Detained Licenses List, Detain License Application, Release Detained License Application, Manage Drivers, Applications Dashboard, UI improvements, and validations |
| Update 5 | Added Renew Local Driving License Application and Replacement License Application |
| Update 4 | Added International License Applications (list, new application, person/license details, and license history) |
| Update 3 | Added Local Driving License Applications, Test Appointments, Issue License (First Time), Show License Info, and Person License History |
| Update 2 | Added Manage Application Types, Update Application Type, Manage Test Types, and Update Test Type |
| Update 1 | Added Login, Main screen, Manage People, Manage Users, Account Settings, and User Menu |

---

## 📸 Screenshots

### Login
![Login](screenshots/login.PNG)

### Main Screen
| Collapsed sidebar | Expanded sidebar |
|---|---|
| ![Main](screenshots/Main.PNG) | ![Main expanded](screenshots/Main2.PNG) |

### Manage People
![Manage People](screenshots/ManagePeople.PNG)

| Add / Update Person | Person Details |
|---|---|
| ![Add Person](screenshots/AddUpdatePersonInfo.PNG) | ![Person Info](screenshots/PersonInfo.PNG) |

### Manage Users
![Manage Users](screenshots/ManageUsers.PNG)

| Add New User | User Details | Change Password |
|---|---|---|
| ![Add User](screenshots/AddUpdateUser.PNG) | ![User Info](screenshots/UserInfo.PNG) | ![Change Password](screenshots/ChangePassword.PNG) |

### Account Settings & User Menu
| Account Settings | Current User Info | Change Password (current user) | User Menu |
|---|---|---|---|
| ![Account Settings](screenshots/AccountSettings.PNG) | ![Current User Info](screenshots/CurrentUserInfo.PNG) | ![Current User Change Password](screenshots/CurrentUserChangePassword.PNG) | ![User Menu](screenshots/UserMenu.PNG) |

### Application Types
| Application Types List | Update Application Type |
|---|---|
| ![Manage Application Types](screenshots/ManageApplicationTypes.PNG) | ![Update Application Type](screenshots/UpdateApplicationType.PNG) |

### Test Types
| Test Types List | Update Test Type |
|---|---|
| ![Manage Test Types](screenshots/ManageTestTypes.PNG) | ![Update Test Type](screenshots/UpdateTestType.PNG) |

### Local Driving License Applications
![Local Driving License Applications](screenshots/LocalDrivingLicenseApplications.PNG)

| New Application (Personal Info) | New Application (Application Info) |
|---|---|
| ![Add New Driving License Application](screenshots/AddNewDrivingLicenseApplication.PNG) | ![Add New Driving License Application 2](screenshots/AddNewDrivingLicenseApplication2.PNG) |

| Update Application | Application Details |
|---|---|
| ![Update Driving License Application](screenshots/UpdateDrivingLicenseApplication.PNG) | ![Local Driving License Application Info](screenshots/LocalDrivingLicenseApplicationsInfo.PNG) |

### Test Appointments
| Vision Test Appointments | Schedule Test | Take Test |
|---|---|---|
| ![Vision Test Appointment](screenshots/VisionTestAppointment.PNG) | ![Schedule Test](screenshots/ScheduleTest.PNG) | ![Take Test](screenshots/TakeTest.PNG) |

### Licenses
| Issue License (First Time) | Show License Info |
|---|---|
| ![Issue Driver License First Time](screenshots/IssueDriverLicenseFirstTime.PNG) | ![Show License Info](screenshots/ShowLicenseInfo.PNG) |

### Person License History
![Person License History](screenshots/PersonLicenseHistory.PNG)

### International License Applications
![International License Applications](screenshots/InternationalLicenseApplicationsList.PNG)

![Add International Application](screenshots/AddInternationalApplication.PNG)

### Renew & Replace License
| Renew Local Driving License | Replacement License |
|---|---|
| ![Renew Local Driving License Application](screenshots/RenewLocalDrivingLicenseApplication.PNG) | ![Replacement License Application](screenshots/ReplacementLicenseApplication.PNG) |

### Manage Drivers
![Manage Drivers](screenshots/ManageDrivers.PNG)

### Detained Licenses
![Detained Licenses List](screenshots/DetainedLicensesList.PNG)

| Detain License | Release Detained License |
|---|---|
| ![Detain License Application](screenshots/DetainLicenseApplication.PNG) | ![Release Detained License Application](screenshots/ReleaseDetainedLicenseApplication.PNG) |

---

## 📁 Project Structure

```
DVLD/
├── DVLDBusinessLayer/         # Business logic layer
├── DVLDDataAccess/       # Database access layer
├── DVLDPresentationLayer/     # Windows Forms UI
├── Database/              # DVLD_Database.sql (database script)
└── screenshots/           # README images
```


---

## 📋 Requirements

Make sure the following are installed before running the project:

| Requirement | Details |
|-------------|---------|
| **Operating System** | Windows 10 or later (Windows Forms application) |
| **IDE** | Visual Studio 2022 (version 17.13 or later) or newer, with the **.NET desktop development** workload |
| **Framework** | .NET Framework 4.8 |
| **Database** | SQL Server 2012 or later (Express edition is enough) |
| **Database Tool** | SQL Server Management Studio (SSMS) |
| **UI Library** | [ReaLTaiizor](https://www.nuget.org/packages/ReaLTaiizor) 3.8.2.1, restored automatically from NuGet on the first build |

> **Note:** An internet connection is required on the first build so that Visual Studio can restore the NuGet packages.
> The solution file uses the `.slnx` format, which is not supported by older versions of Visual Studio.

---

## ⚙️ Getting Started

### Setup
1. Clone the repository:
   ```bash
   git clone https://github.com/devMahmoud0/DVLD.git
   ```
2. Set up the database using the SQL script `DVLD_Database.sql` in the `Database` folder:
   1. Open **SQL Server Management Studio (SSMS)** and connect to your SQL Server instance.
   2. Open the script: **File → Open → File…** and select `Database/DVLD_Database.sql`.
   3. Click **Execute** (or press `F5`) to run the script and create the database with its data.
3. Update the connection string in the Data Access layer (`DVLDDataAccess`) to match your SQL Server instance name.
4. Open the solution in Visual Studio, set `DVLDPresentationLayer` as the startup project, and run it.

### Default Login

Use the following credentials to sign in to the system:

| Username | Password |
|----------|----------|
| `admin` | `admin` |

---

## 🗺️ Roadmap

- [x] Login system
- [x] Main screen and navigation
- [x] People management
- [x] Users management
- [x] Account settings
- [x] Application types
- [x] Test types
- [x] Local driving license applications
- [x] Tests and appointments
- [x] Issue first-time license and license history
- [x] International license applications
- [x] Renew and replace licenses
- [x] Detain / release licenses
- [x] Drivers
- [x] Improvements to the Applications page (dashboard, UI, and validations)
- [ ] Dashboard: licenses issued per month and recent activity
- [ ] Reports

---

## 🙏 Credits

- **Icons:** [Flaticon](https://www.flaticon.com) – thanks to the Flaticon authors for the icons used in the application.
- **UI Controls:**
  - [ReaLTaiizor](https://github.com/Taiizor/ReaLTaiizor)
  - [MaterialSkin](https://github.com/IgnaceMaes/MaterialSkin)

---

## 👤 Author

**Mahmoud Abdelhady** – [LinkedIn](https://linkedin.com/in/mahmoud-abdelhady1/) – [GitHub](https://github.com/devMahmoud0)

---

## 📄 License

_Specify a license (e.g., MIT) or remove this section._