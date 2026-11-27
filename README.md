# Contact Management System

A simple **F# Contact Management System** built with Windows Forms, applying Functional Programming concepts and basic software design principles.

## Features

- Add contacts (Name, Phone, Email).
- Search contacts by name or phone.
- Edit existing contacts.
- Delete contacts.
- Store and manage contacts using F# Records and immutable Maps.
- Validate contact information.
- Unit testing for core operations.

## Project Structure

```text
Contact-Management-System/
│
├── ContactManagementSystem.sln     
├── README.md                       
├── .gitignore                        
│
├── src/
│   └── ContactManagementSystem/
│       ├── ContactManagementSystem.fsproj
│       │                                  # Main application configuration
│       ├── Program.fs                    # Application entry point
│       │
│       ├── Domain/
│       │   ├── ContactTypes.fs           # Contact-related error types
│       │   └── Contact.fs                # Contact record and pure helpers
│       │
│       ├── Services/
│       │   ├── ContactValidation.fs      # Contact validation rules
│       │   └── ContactOperations.fs      # Contact management operations
│       │
│       └── UI/
│           ├── UIHelpers.fs              # Reusable UI helper functions
│           ├── ContactForm.fs            # Add/Edit contact dialog
│           └── MainForm.fs               # Main application window
│
└── tests/
    └── ContactManagementSystem.Tests/
        ├── ContactManagementSystem.Tests.fsproj
        │                                  # Test project configuration
        ├── ContactTests.fs               # Contact and validation tests
        └── ContactOperationsTests.fs    # Contact operations tests
```

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd Contact-Management-System
```

### 2. Open the Project

Open the solution file using Visual Studio or VS Code:

```text
ContactManagementSystem.sln
```

### 3. Restore Dependencies

```bash
dotnet restore
```

### 4. Build and Run

```bash
dotnet build
dotnet run --project src/ContactManagementSystem
```

### 5. Run Tests

```bash
dotnet test
```

## Team Collaboration & Git Workflow

The project has **4 team members**. Each member must work on a dedicated branch based on their responsibility.

### Branch Naming

```text
main
domain
services
ui
testing
```

### Workflow

1. Clone the repository.
2. Switch to your assigned branch.
3. Work only on the files assigned to you.
4. Commit your changes with clear and meaningful messages.
5. Push your branch to GitHub.
6. Open a Pull Request targeting `main`.
7. Wait for review and approval before merging.

###

> **Important:**
>
> - Do not work directly on `main`.
> - Each member must use their assigned branch.
> - Do not commit `bin/`, `obj/`, or generated build files.
> - Keep commits focused and meaningful.
> - Test your changes before opening a Pull Request.
> - Follow the agreed file responsibilities.
> - All changes must be merged into `main` through Pull Requests.

## Architecture

The project follows a simple layered structure:

```text
UI → Services → Domain
```

- **Domain:** Defines the core contact data and error types.
- **Services:** Handles validation and contact operations.
- **UI:** Provides the Windows Forms interface.
- **Tests:** Verifies the core functionality independently of the UI.

## Team Members

| Member  | Responsibility   | Branch     |
| ------- | ---------------- | ---------- |
| Mustafa | Domain           | `domain`   |
| Saber   | Services         | `services` |
| Ammar   | Windows Forms UI | `ui`       |
| Omar    | Unit Testing     | `testing`  |

---
