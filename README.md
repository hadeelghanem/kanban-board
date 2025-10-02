# Kanban Board – Project Management System 

This repository contains my team’s solution for the **Kanban Board Project**, part of the Intoduction to Software Engineering course.  
The goal of the project was to design and implement a **backend and frontend system for a Kanban board** in **C#**, with support for users, boards, tasks, persistence, and logging.

---

## Overview
- Implemented using **N-Tier architecture**:
  - **Business Layer** – core logic (users, boards, tasks, rules).  
  - **Service Layer** – API for client communication.  
  - **Data Access Layer** – SQLite database for persistence.  

- Developed incrementally across **3 milestones**:
  - **Milestone 1** – OOP design and service/business layers.  
  - **Milestone 2** – database integration (SQLite) and logging with log4net.  
  - **Milestone 3** – extended functionality, testing, and full documentation.  

---

## Features
- **User Management** – register, login, logout, and password validation.  
- **Board Management** – create/delete boards, join/leave, transfer ownership.  
- **Task Management** – add, update, assign, and move tasks across columns.  
- **Constraints** – unique IDs, column limits, and role-based permissions.  
- **Persistence** – all data stored in **SQLite (`kanban.db`)**.  
- **Logging** – activity and error logging with **log4net**.  
- **Testing** – backend acceptance tests covering all requirements.  

---

## Skills Gained
- **C# OOP** principles (encapsulation, inheritance, abstraction).  
- Designing with **N-Tier architecture**.  
- Database integration with **SQLite**.  
- Logging and error handling in production systems.  
- Test-driven development and acceptance testing.  
- Collaborative workflow using **GitHub Flow**.
- Teamwork.  

---

## ▶️ How to Run
1. Clone the repository.  
2. Open the solution in **Visual Studio**.  
3. Build the project (`Backend` and `BackendTests`).  
4. Run `BackendTests` to validate functionality.  
5. Database (`kanban.db`) is automatically loaded from the project root.  
