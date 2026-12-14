# Student Information Management System (SIMS) - Unit 20: APDP

**Student:** Pham The An (BH00858)  
**Class:** SE08202 | **Group:** Group 8  
**Qualification:** Pearson BTEC Level 5 Higher National Diploma in Computing  
**Unit:** Unit 20: Applied Programming and Design Principles  

## Overview
SIMS is a layered **ASP.NET Core 8.0 MVC** application engineered using **Object-Oriented Programming (OOP)**, **SOLID principles**, **Clean Coding practices**, and the **Repository Design Pattern** to process large CSV datasets (100,000+ student records) with constant $O(1)$ streaming memory and $O(1)$ dictionary-indexed lookups.

## Solution Architecture
```text
SIMS.Solution/
├── SIMS.Solution.sln
├── SIMS.Core/              # Domain entities, DTOs, and repository/service interfaces
├── SIMS.Infrastructure/    # CSV persistence, O(1) dictionary indexing, ReaderWriterLockSlim, BCrypt hashing
├── SIMS.Services/          # Business services (StudentService, CourseService, AuthService) & Validators
├── SIMS.Web/               # ASP.NET Core MVC Controllers, Razor Views, DI Composition Root, CSV Data
└── SIMS.Tests/             # 24 automated Unit, Integration, 100k-row Performance, and RBAC tests
```

## Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Quick Start

### 1. Build the Solution
```bash
dotnet build SIMS.Solution.sln --configuration Release
```

### 2. Run the Web Application
```bash
dotnet run --project SIMS.Web/SIMS.Web.csproj
```
Open `https://localhost:5001` or `http://localhost:5000` in your browser.

**Demo Accounts (RBAC):**
- **Administrator:** `admin@uni.edu.vn` / `Admin@123`
- **Faculty:** `faculty@uni.edu.vn` / `Faculty@123`
- **Student:** `student@uni.edu.vn` / `Student@123`

### 3. Execute Automated Tests (24 Tests)
```bash
dotnet test SIMS.Solution.sln --configuration Release --verbosity normal
```
