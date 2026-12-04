# Pet Care Management System

A web-based Pet Care Management System designed to organize and manage pet-related information and care activities. The application provides a structured way to manage pet records and other pet care operations through a web interface.

## Features

- **Pet Management:** Manage pet information and records.
- **Owner Management:** Organize pet owner information.
- **Appointment Management:** Manage pet care appointments.
- **Medical Records:** Store and manage pet health-related information.
- **Vaccination Records:** Maintain vaccination information.
- **Billing Management:** Manage billing-related records.
- **User Management:** Manage application users.
- **Web Interface:** Access the system through a browser-based interface.

## Technologies Used

- **Backend:** C#, ASP.NET Core [verify framework]
- **Frontend:** HTML, CSS, JavaScript [verify]
- **Database:** [SQL Server / other actual database]
- **Development Tools:** Visual Studio / VS Code [include only what you used]
- **Version Control:** Git and GitHub

## Project Structure

```text
pet_care/
│
├── Controllers/       # Handles application requests
├── Data/              # Database-related code
├── Models/            # Application data models
├── [Frontend files]/  # Web pages and client-side code
├── database.sql       # Database creation/setup script
├── Program.cs         # Application entry point
└── PetCareAPI.csproj  # Project configuration
```

## System Architecture

The application follows a basic client-server structure:

1. **Frontend:** Provides the user interface.
2. **Backend:** Handles application logic and requests using C#.
3. **Database:** Stores pet, owner, appointment, and other application records.

## Installation and Setup

### Prerequisites

- .NET SDK [required version]
- [Database software and version]
- Git
- Visual Studio or Visual Studio Code

### 1. Clone the repository

```bash
git clone https://github.com/naabiiill/pet_care.git
```

### 2. Open the project

```bash
cd pet_care
```

Open the project using Visual Studio or VS Code.

### 3. Configure the database

- Open the provided `database.sql` file.
- Execute the SQL script in your database management tool.
- Update the database connection string in the application configuration.

### 4. Restore dependencies

```bash
dotnet restore
```

### 5. Run the application

```bash
dotnet run
```

### Dashboard
<img width="1893" height="910" alt="Screenshot 2026-12-04 201239" src="https://github.com/user-attachments/assets/ef7670bb-0cbd-43ad-86c9-63b9573ec1d1" />


### Pet Management
<img width="1906" height="908" alt="Screenshot 2026-12-04 201334" src="https://github.com/user-attachments/assets/65649257-7075-4ecf-94e0-eb825d07126d" />


### Appointment Management
<img width="1918" height="907" alt="Screenshot 2026-12-04 201352" src="https://github.com/user-attachments/assets/0bc8ced7-cc5e-4a0b-bb1f-383df3bb852e" />


### Medical Records
<img width="1919" height="914" alt="Screenshot 2026-12-04 201403" src="https://github.com/user-attachments/assets/92c1b15b-4522-4384-a30c-a05b071dc0e8" />


## Future Improvements

- Improve user authentication and authorization.
- Add additional reporting and analytics features.
- Improve responsive design for mobile devices.
- Enhance data validation and error handling.

## Author

**Nabil Mahmuud**

- GitHub: https://github.com/naabiiill
- LinkedIn: https://www.linkedin.com/in/nabil-mahmud-51551334a/
