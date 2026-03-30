# Monthly Meal Plan Booking Module

A full-stack web application for managing monthly meal plan subscriptions with a React.js frontend and ASP.NET Core Web API backend.

## Features

- **Weekly Menu Display** - View breakfast, lunch, and dinner options for each day
- **3 Subscription Plans** - Basic (₹2000), Healthy (₹3000), Choice (₹4000)
- **Booking Form** - Form validation, duplicate prevention
- **Admin Panel** - View all bookings, search, filter, toggle status
- **Responsive Design** - Works on desktop, tablet, and mobile

## Tech Stack

- **Frontend:** React.js 18, React Router 6, Vite
- **Backend:** ASP.NET Core 8.0 Web API
- **Database:** MySQL 8.0
- **ORM:** Entity Framework Core 8.0

## Project Structure

```
MealPlan/
├── backend/                    # ASP.NET Core Web API
│   ├── Controllers/           # API endpoints
│   ├── Models/                # Database models
│   ├── DTOs/                 # Data transfer objects
│   ├── Data/                 # Database context
│   ├── Services/             # Business logic
│   └── Program.cs            # Entry point
├── frontend/                  # React.js application
│   ├── src/
│   │   ├── components/       # React components
│   │   ├── pages/           # Page components
│   │   ├── context/         # State management
│   │   ├── services/        # API services
│   │   └── styles/          # CSS styles
│   └── package.json
├── database/                  # Database scripts
│   └── schema.sql
├── SPEC.md                   # Project specification
└── README.md
```

## Prerequisites

- Node.js 18+ and npm
- .NET 8.0 SDK
- MySQL 8.0

## Setup Instructions

### 1. Database Setup

1. Install MySQL Server 8.0
2. Open MySQL terminal or MySQL Workbench
3. Run the database schema script:

```bash
mysql -u root -p < database/schema.sql
```

Or manually execute the SQL commands in `database/schema.sql`.

### 2. Backend Setup

1. Navigate to the backend folder:
```bash
cd backend
```

2. Update the connection string in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=mealplan_db;User=root;Password=YOUR_PASSWORD;"
}
```

3. Restore dependencies and run:
```bash
dotnet restore
dotnet run
```

The API will start at `http://localhost:5000`. Swagger UI is available at `http://localhost:5000/swagger`.

### 3. Frontend Setup

1. Open a new terminal, navigate to the frontend folder:
```bash
cd frontend
```

2. Install dependencies:
```bash
npm install
```

3. Start the development server:
```bash
npm run dev
```

The frontend will start at `http://localhost:3000`.

## API Endpoints

### Bookings

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/bookings` | Get all bookings |
| GET | `/api/bookings/{id}` | Get booking by ID |
| POST | `/api/bookings` | Create new booking |
| PATCH | `/api/bookings/{id}/status` | Update booking status |

### Menu

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/menus` | Get weekly menu |
| GET | `/api/menus/plans` | Get all plans |

## Sample Request

### Create Booking (POST /api/bookings)

```json
{
  "name": "John Doe",
  "phone": "9876543210",
  "planId": 2,
  "startDate": "2026-04-01",
  "mealPreference": "Veg"
}
```

### Response (201 Created)

```json
{
  "id": 1,
  "name": "John Doe",
  "phone": "9876543210",
  "planId": 2,
  "planName": "Healthy Plan",
  "planPrice": 3000,
  "startDate": "2026-04-01T00:00:00",
  "mealPreference": "Veg",
  "status": "Active",
  "totalPrice": 3000,
  "createdAt": "2026-03-29T10:00:00"
}
```

## Features Overview

### Home Page
- Hero section with call-to-action
- Weekly menu preview
- Plan selection cards
- Booking form

### Menu Page
- Full weekly menu view
- Day selector
- Meal type tabs (Breakfast/Lunch/Dinner)
- Veg/Non-Veg indicators

### Plans Page
- 3 subscription plan cards
- Feature comparison
- Selection state persistence (localStorage)

### Admin Panel
- All bookings in a table
- Search by name or phone
- Filter by status (All/Active/Cancelled)
- Toggle booking status
- Pagination

## Validation Rules

- **Name:** Required, minimum 2 characters
- **Phone:** Required, exactly 10 digits
- **Start Date:** Required, must be today or future
- **Meal Preference:** Optional (Veg/Non-Veg)
- **Duplicate Prevention:** Phone number must be unique

## Troubleshooting

### Database Connection Issues
- Ensure MySQL is running
- Check connection string in `appsettings.json`
- Verify username and password

### CORS Issues
- Backend is configured to allow requests from `http://localhost:3000`
- If using different port, update CORS policy in `Program.cs`

### Frontend Not Loading
- Ensure backend is running on port 5000
- Check if port 3000 is available
- Try clearing browser cache

## Future Improvements

- User authentication
- Email/SMS notifications
- Payment integration
- Real-time dashboard
- Export bookings to CSV/Excel
- Docker deployment

## License

This project is for educational purposes.
