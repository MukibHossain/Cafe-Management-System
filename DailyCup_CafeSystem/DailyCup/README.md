# Daily Cup - Cafe Management System

A comprehensive, role-based cafe management system built with ASP.NET Core 8 MVC, Entity Framework, and MySQL.

## ✨ Features

### 🧑‍💻 Customer Panel
- **Browse Menu**: Filter products by category (Coffee, Cold Drinks, Pastries, etc.).
- **Shopping Cart**: Add items, adjust quantities, and checkout.
- **Order Tracking**: Visual progress bar for live status (Pending → Preparing → Ready → Completed).
- **Reviews**: After completion, rate and review products with a star-rating system.
- **User Profile**: View stats (total spent, completed orders) and your top favorite items.

### 🧑‍🍳 Manager Panel
- **Order Queue**: Monitor incoming orders in real-time.
- **Status Management**: Move orders through Preparing, Ready, and Completed.
- **Inventory Tracking**: Monitor stock levels of ingredients (Milk, Beans, Sugar).
- **Low-Stock Alerts**: Visual red indicators for items below threshold.

### 🔑 Admin Panel
- **Analytics Dashboard**: Visual charts (Chart.js) showing:
  - Daily Revenue (Last 7 Days)
  - Top Selling Products
  - Orders by Status (Doughnut chart)
  - Peak Ordering Hours (Line chart)
- **Staff Management**: Create, edit, and deactivate Manager and Admin accounts.
- **Menu/Inventory CRUD**: Full control over products and stock items.

---

## 🚀 Setup Instructions

### 1. Prerequisites
- **MySQL Server** (Running on `localhost:3306`)
- **.NET 8 SDK**
- **Visual Studio 2022** (Optional, for development)

### 2. Configuration
Update the `DefaultConnection` in `appsettings.json` to match your local MySQL credentials:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=DailyCupDb;User Id=root;Password=YOUR_PASSWORD;"
}
```

### 3. Database Initialization
Run the following commands in the project root:
```powershell
dotnet ef database update
```

### 4. Running the Project
```powershell
dotnet run
```
Then open **http://localhost:5048** in your browser.

---

## 🔑 Login Credentials (Seed Data)

| Role | Username | Password |
|---|---|---|
| **Admin** | `admin` | `admin123` |
| **Customer** | `customer1` | `customer123` |
| **Manager** | `manager1` | `manager123` |

---

## 🏃 How to Run (Without Terminal)

1. **One-Click Launch**: In the project root, simply **double-click** the `Run_DailyCup.bat` file. This will start the server automatically for you.
2. **Visual Studio**: Open the project and press **Ctrl+F5**. This starts the site without a persistent debugger or console requirement.

---

## 🛠️ Technology Stack
- **Backend**: C#, ASP.NET Core 8 MVC
- **Database**: Entity Framework Core, MySql
- **Frontend**: Razor Pages, Tailwind CSS (Vanilla), Chart.js
- **Security**: BCrypt.Net-Next (Secure Hashing)
