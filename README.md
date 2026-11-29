# 🚗 DVLD – Driving & Vehicle License Department

A desktop application for managing driving license services: from registering people and managing system users, to handling license applications, tests, and licenses.

> ⚠️ **Project status: Work in progress.** Features are being added step by step. See the [Progress](#-progress) section for the latest updates.

---

## 🛠️ Tech Stack

> _Edit this list to match your project._

- **Language:** C#
- **Framework:** .NET (Windows Forms)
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
| Applications | Driving license services, manage applications, application types, test types, detain licenses | 🚧 Menu UI only (screens not built yet) |
| Drivers | Manage drivers and their license history | ⬜ Not started |
| Test Appointments | Schedule and retake tests | ⬜ Not started |
| Licenses | Issue, renew, replace (lost/damaged), international license | ⬜ Not started |
| Detain / Release License | Detain and release licenses with fines | ⬜ Not started |

**Legend:** ✅ Done · 🚧 In progress · ⬜ Not started

---

## 📈 Progress

### Latest Update – 2026-11-29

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

**In progress / next:**
- Applications section screens (Driving License Services, Manage Applications, Application Types, Test Types, Detain Licenses).
- Drivers section.

### Changelog

| Date | Update |
|------|--------|
| 2026-11-29 | Added Login, Main screen, Manage People, Manage Users, Account Settings, and User Menu |

---

## 📸 Screenshots

### Login
![Login](screenshots/login.png)

### Main Screen
| Collapsed sidebar | Expanded sidebar |
|---|---|
| ![Main](screenshots/main.png) | ![Main expanded](screenshots/main2.png) |

### Manage People
![Manage People](screenshots/managepeople.png)

| Add / Update Person | Person Details |
|---|---|
| ![Add Person](screenshots/addupdatepersoninfo.png) | ![Person Info](screenshots/personinfo.png) |

### Manage Users
![Manage Users](screenshots/manageusers.png)

| Add New User | User Details | Change Password |
|---|---|---|
| ![Add User](screenshots/addupdateuser.png) | ![User Info](screenshots/userinfo.png) | ![Change Password](screenshots/changepassword.png) |

### Account Settings & User Menu
| Account Settings | Current User Info | Change Password (current user) | User Menu |
|---|---|---|---|
| ![Account Settings](screenshots/accountsettings.png) | ![Current User Info](screenshots/currentuserinfo.png) | ![Current User Change Password](screenshots/currentuserchangepassword.png) | ![User Menu](screenshots/usermenu.png) |

---

## 📁 Project Structure

```
DVLD/
├── DVLD_Presentation/     # Windows Forms UI
├── DVLD_Business/         # Business logic layer
├── DVLD_DataAccess/       # Database access layer
├── Database/              # SQL scripts / backup
└── screenshots/           # README images
```

> _Adjust folder names to match your solution._

---

## ⚙️ Getting Started

### Prerequisites
- Visual Studio 2022 (or later)
- SQL Server (Express is enough)
- .NET Framework / .NET SDK matching the project

### Setup
1. Clone the repository:
   ```bash
   git clone https://github.com/<devMahmoud0>/DVLD.git
   ```
2. Restore the database from the `Database` folder (script or `.bak`).
3. Update the connection string in the Data Access layer.
4. Open the solution in Visual Studio and run the project.

---

## 🗺️ Roadmap

- [x] Login system
- [x] Main screen and navigation
- [x] People management
- [x] Users management
- [x] Account settings
- [ ] Applications (types, test types, license services)
- [ ] Drivers
- [ ] Tests and appointments
- [ ] Licenses (issue, renew, replace, detain/release)
- [ ] Reports and improved validation

---

## 👤 Author

**Mahmoud Abdelhady** – [GitHub](https://github.com/<devMahmoud0>)

---

## 📄 License

_Specify a license (e.g., MIT) or remove this section._
