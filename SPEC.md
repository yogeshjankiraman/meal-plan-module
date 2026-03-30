# Monthly Meal Plan Booking Module - Specification

## 1. Concept & Vision

A clean, modern meal plan booking system where users can browse weekly menus, select subscription plans, and book meal services. The application features a user-friendly interface for customers to subscribe to meal plans and an admin panel for managing bookings.

**Personality:** Professional, trustworthy, health-focused with warm, inviting design that makes healthy eating feel accessible and convenient.

## 2. Design Language

### Aesthetic Direction
Modern minimalist with food-focused imagery. Clean cards with subtle shadows, warm accent colors that evoke freshness and appetite.

### Color Palette
- **Primary:** #4CAF50 (Fresh Green)
- **Secondary:** #FF9800 (Warm Orange)
- **Accent:** #2196F3 (Trust Blue)
- **Background:** #F5F5F5 (Light Gray)
- **Card Background:** #FFFFFF (White)
- **Text Primary:** #333333 (Dark Gray)
- **Text Secondary:** #666666 (Medium Gray)
- **Success:** #4CAF50 (Green)
- **Error:** #F44336 (Red)
- **Veg Badge:** #4CAF50 (Green)
- **Non-Veg Badge:** #F44336 (Red)

### Typography
- **Headings:** 'Poppins', sans-serif (600-700 weight)
- **Body:** 'Inter', sans-serif (400-500 weight)
- **Fallback:** system-ui, -apple-system, sans-serif

### Spatial System
- Base unit: 8px
- Container max-width: 1200px
- Card padding: 24px
- Section spacing: 48px
- Border radius: 12px (cards), 8px (buttons), 6px (inputs)

### Motion Philosophy
- Page transitions: Fade in 300ms ease-out
- Card hover: Scale 1.02, shadow increase, 200ms ease
- Button interactions: Background color shift, 150ms ease
- Form feedback: Shake animation on error, 300ms
- Success messages: Slide down + fade in, 400ms

## 3. Layout & Structure

### Page Structure
1. **Header/Navigation**
   - Logo/Brand name
   - Navigation links: Home, Menu, Plans, Admin
   - Mobile hamburger menu

2. **Hero Section (Home)**
   - Welcome message
   - CTA button to book now
   - Background gradient overlay

3. **Menu Section**
   - Weekly menu cards
   - Tabs for Breakfast/Lunch/Dinner
   - 7-day grid view
   - Veg/Non-Veg indicators

4. **Plans Section**
   - 3 plan cards in a row (stack on mobile)
   - Price, features list, CTA button
   - Selected state styling

5. **Booking Form Section**
   - Clean form layout
   - Real-time validation
   - Success/Error feedback

6. **Admin Panel (Separate Route)**
   - Bookings table
   - Search/Filter functionality
   - Status badges

### Responsive Strategy
- Desktop: 3-column plan cards, horizontal menu tabs
- Tablet: 2-column, stacked where needed
- Mobile: Single column, collapsible sections, bottom navigation

## 4. Features & Interactions

### Menu Display
- Display 7-day menu (current week)
- Toggle between Breakfast, Lunch, Dinner
- Each item shows: Name, Veg/Non-Veg badge
- Hover effect on menu items

### Plan Selection
- Three plans: Basic (₹2000), Healthy (₹3000), Choice (₹4000)
- Click to select (visual feedback)
- Only one plan selectable at a time
- Price updates based on selection

### Booking Form
**Fields:**
- Name (required, min 2 chars)
- Phone Number (required, 10 digits)
- Start Date (required, must be future date)
- Meal Preference (optional: Veg/Non-Veg)

**Validation:**
- Real-time validation on blur
- Error messages below fields
- Submit disabled until valid
- Phone format: 10 digits only
- Prevent duplicate phone numbers

**States:**
- Default: Empty form
- Filling: Real-time feedback
- Submitting: Loading spinner
- Success: Green confirmation message
- Error: Red error message with details

### Admin Panel
- Table columns: Name, Phone, Plan, Start Date, Status
- Search by name or phone
- Filter by status (All/Active/Cancelled)
- Toggle status (Active ↔ Cancelled)
- Sort by any column
- Pagination (10 items per page)

### Error Handling
- Network errors: Retry option
- Validation errors: Field-level messages
- Duplicate booking: Clear error message
- Server errors: Generic error with support contact

## 5. Component Inventory

### Header Component
- Logo (text-based: "MealPlan")
- Navigation links
- Active state indicator
- Mobile menu toggle
- States: Default, Mobile expanded

### MenuCard Component
- Day header
- Meal type tabs
- Item list with Veg/Non-Veg badges
- States: Default, Active tab, Empty day

### PlanCard Component
- Plan name
- Price display
- Feature list (checkmark icons)
- Select button
- States: Default, Hover, Selected, Disabled

### FormInput Component
- Label
- Input field
- Error message
- States: Default, Focus, Error, Disabled

### Button Component
- Text content
- Loading spinner (optional)
- States: Default, Hover, Active, Loading, Disabled

### BookingTable Component
- Header row
- Data rows with badges
- Empty state message
- States: Loading, Data, Empty, Error

### Alert Component
- Message text
- Type (success/error/info)
- Dismiss button
- States: Visible, Dismissing (fade out)

## 6. Technical Approach

### Frontend (React.js)
- **Routing:** React Router v6
- **State Management:** React Context + useReducer
- **Styling:** CSS Modules or styled-components
- **HTTP Client:** Fetch API
- **Validation:** Custom hooks

### Backend (ASP.NET Core Web API)
- **Framework:** ASP.NET Core 8.0
- **ORM:** Entity Framework Core
- **Database:** MySQL
- **API Style:** REST

### API Endpoints

#### POST /api/bookings
Create a new booking
```json
Request:
{
  "name": "string",
  "phone": "string",
  "planId": "number",
  "startDate": "date",
  "mealPreference": "string"
}

Response (201):
{
  "id": "number",
  "name": "string",
  "phone": "string",
  "planName": "string",
  "totalPrice": "number",
  "startDate": "date",
  "status": "string",
  "createdAt": "datetime"
}

Response (400 - Validation Error):
{
  "errors": {
    "field": ["error message"]
  }
}

Response (409 - Duplicate):
{
  "error": "A booking with this phone number already exists"
}
```

#### GET /api/bookings
Get all bookings
```json
Response (200):
[
  {
    "id": "number",
    "name": "string",
    "phone": "string",
    "planId": "number",
    "planName": "string",
    "planPrice": "number",
    "startDate": "date",
    "mealPreference": "string",
    "status": "string",
    "createdAt": "datetime"
  }
]
```

#### PATCH /api/bookings/{id}/status
Update booking status
```json
Request:
{
  "status": "Active" | "Cancelled"
}

Response (200):
{
  "id": "number",
  "status": "string"
}
```

#### GET /api/menus
Get weekly menu
```json
Response (200):
{
  "weekStart": "date",
  "days": [
    {
      "date": "date",
      "dayName": "string",
      "breakfast": [
        { "name": "string", "type": "Veg" | "NonVeg" }
      ],
      "lunch": [...],
      "dinner": [...]
    }
  ]
}
```

### Data Model

#### Plan
- Id (int, PK)
- Name (string)
- Price (decimal)
- Description (string)
- IsActive (bool)

#### Booking
- Id (int, PK)
- Name (string)
- Phone (string, unique)
- PlanId (int, FK)
- StartDate (date)
- MealPreference (string, nullable)
- Status (string: Active/Cancelled)
- TotalPrice (decimal)
- CreatedAt (datetime)
- UpdatedAt (datetime)

#### MenuItem
- Id (int, PK)
- Name (string)
- Type (string: Veg/NonVeg)
- MealType (string: Breakfast/Lunch/Dinner)
- DayOfWeek (int: 0-6)
- IsActive (bool)

### Database Schema (MySQL)
```sql
CREATE DATABASE mealplan_db;

USE mealplan_db;

CREATE TABLE Plans (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(50) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Description TEXT,
    IsActive BOOLEAN DEFAULT TRUE
);

CREATE TABLE Bookings (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(100) NOT NULL,
    Phone VARCHAR(10) NOT NULL UNIQUE,
    PlanId INT NOT NULL,
    StartDate DATE NOT NULL,
    MealPreference VARCHAR(10),
    Status VARCHAR(20) NOT NULL DEFAULT 'Active',
    TotalPrice DECIMAL(10,2) NOT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (PlanId) REFERENCES Plans(Id)
);

CREATE TABLE MenuItems (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(100) NOT NULL,
    Type VARCHAR(10) NOT NULL,
    MealType VARCHAR(20) NOT NULL,
    DayOfWeek INT NOT NULL,
    IsActive BOOLEAN DEFAULT TRUE
);
```

## 7. Project Structure

```
MealPlan/
├── backend/
│   ├── Controllers/
│   │   ├── BookingsController.cs
│   │   └── MenusController.cs
│   ├── Models/
│   │   ├── Booking.cs
│   │   ├── Plan.cs
│   │   └── MenuItem.cs
│   ├── DTOs/
│   │   ├── BookingDto.cs
│   │   └── MenuDto.cs
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Services/
│   │   ├── IBookingService.cs
│   │   └── BookingService.cs
│   ├── Program.cs
│   └── appsettings.json
├── frontend/
│   ├── src/
│   │   ├── components/
│   │   │   ├── Header.jsx
│   │   │   ├── MenuCard.jsx
│   │   │   ├── PlanCard.jsx
│   │   │   ├── BookingForm.jsx
│   │   │   └── BookingTable.jsx
│   │   ├── pages/
│   │   │   ├── Home.jsx
│   │   │   ├── Menu.jsx
│   │   │   ├── Plans.jsx
│   │   │   └── Admin.jsx
│   │   ├── context/
│   │   │   └── AppContext.jsx
│   │   ├── services/
│   │   │   └── api.js
│   │   ├── styles/
│   │   │   └── App.css
│   │   ├── App.jsx
│   │   └── index.js
│   ├── public/
│   └── package.json
├── database/
│   └── schema.sql
└── README.md
```
