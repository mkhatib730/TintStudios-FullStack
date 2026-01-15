# TintStudios — Full-Stack Booking & Workflow Platform

A production-style full-stack booking and workflow management system for an automotive window tint business.  
Features real-time job tracking, live admin dashboard, and modern glass-morphism UI.

---

##  Features

- Create & manage customer bookings  
- Live job status updates (Scheduled → In Progress → Completed / Cancelled)  
- Service selection with pricing & time estimates  
- Phone, email & notes capture  
- Admin dashboard interface  
- Modern glass UI styling  
- RESTful backend API  
- Real-time SignalR updates  

---

## Tech Stack

| Layer | Technology |
|------|-----------|
| Frontend | React + Vite |
| Backend | ASP.NET Core Web API |
| Database | Entity Framework Core |
| Styling | Custom Glass UI CSS |
| Real-Time | SignalR |
| Version Control | Git & GitHub |

---

## Project Structure
TintStudios-FullStack

│

├── tintstudios-web        → React frontend

├── TintStudios.Api       → ASP.NET Core backend

├── README.md

---

##  Setup

### Backend
cd TintStudios.Api

dotnet restore

dotnet run

### Frontend
cd tintstudios-web

npm install

npm run dev

---

## System Overview

| Action | Result |
|------|-------|
| Create booking | Stored in database |
| Update status | Live UI updates |
| Service select | Auto pricing & duration |
| Notes & contact | Saved per job |

---

## Demonstrates

- REST API architecture  
- Clean layered design  
- Frontend ↔ Backend integration  
- Database modeling & migrations  
