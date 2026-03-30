-- Meal Plan Booking Module - Database Schema
-- MySQL Database Setup Script

CREATE DATABASE IF NOT EXISTS mealplan_db;
USE mealplan_db;

-- Drop existing tables if they exist
DROP TABLE IF EXISTS Bookings;
DROP TABLE IF EXISTS MenuItems;
DROP TABLE IF EXISTS Plans;

-- Create Plans table
CREATE TABLE Plans (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(50) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Description TEXT,
    IsActive BOOLEAN DEFAULT TRUE
);

-- Create Bookings table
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

-- Create MenuItems table
CREATE TABLE MenuItems (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Name VARCHAR(100) NOT NULL,
    Type VARCHAR(10) NOT NULL,
    MealType VARCHAR(20) NOT NULL,
    DayOfWeek INT NOT NULL,
    IsActive BOOLEAN DEFAULT TRUE
);

-- Insert Plans data
INSERT INTO Plans (Name, Price, Description, IsActive) VALUES
('Basic Plan', 2000.00, 'Basic meals for everyday', TRUE),
('Healthy Plan', 3000.00, 'Nutritious balanced meals', TRUE),
('Choice Plan', 4000.00, 'Premium selection with variety', TRUE);

-- Insert Menu Items for a full week
-- Sunday (DayOfWeek = 0)
INSERT INTO MenuItems (Name, Type, MealType, DayOfWeek, IsActive) VALUES
('Masala Omelette', 'NonVeg', 'Breakfast', 0, TRUE),
('Vegetable Upma', 'Veg', 'Breakfast', 0, TRUE),
('Chicken Biryani', 'NonVeg', 'Lunch', 0, TRUE),
('Dal Tadka with Rice', 'Veg', 'Lunch', 0, TRUE),
('Grilled Fish', 'NonVeg', 'Dinner', 0, TRUE),
('Paneer Butter Masala', 'Veg', 'Dinner', 0, TRUE);

-- Monday (DayOfWeek = 1)
INSERT INTO MenuItems (Name, Type, MealType, DayOfWeek, IsActive) VALUES
('Paratha with Curd', 'Veg', 'Breakfast', 1, TRUE),
('Egg Bhurji', 'NonVeg', 'Breakfast', 1, TRUE),
('Mutton Curry', 'NonVeg', 'Lunch', 1, TRUE),
('Chole Bhature', 'Veg', 'Lunch', 1, TRUE),
('Chicken Tikka', 'NonVeg', 'Dinner', 1, TRUE),
('Mix Veg Curry', 'Veg', 'Dinner', 1, TRUE);

-- Tuesday (DayOfWeek = 2)
INSERT INTO MenuItems (Name, Type, MealType, DayOfWeek, IsActive) VALUES
('Poha', 'Veg', 'Breakfast', 2, TRUE),
('Chicken Sandwich', 'NonVeg', 'Breakfast', 2, TRUE),
('Paneer Fried Rice', 'Veg', 'Lunch', 2, TRUE),
('Butter Chicken', 'NonVeg', 'Lunch', 2, TRUE),
('Vegetable Lasagna', 'Veg', 'Dinner', 2, TRUE),
('Tandoori Chicken', 'NonVeg', 'Dinner', 2, TRUE);

-- Wednesday (DayOfWeek = 3)
INSERT INTO MenuItems (Name, Type, MealType, DayOfWeek, IsActive) VALUES
('Aloo Paratha', 'Veg', 'Breakfast', 3, TRUE),
('Boiled Eggs', 'NonVeg', 'Breakfast', 3, TRUE),
('Rajma Rice', 'Veg', 'Lunch', 3, TRUE),
('Fish Curry', 'NonVeg', 'Lunch', 3, TRUE),
('Mushroom Risotto', 'Veg', 'Dinner', 3, TRUE),
('Chicken Kebab', 'NonVeg', 'Dinner', 3, TRUE);

-- Thursday (DayOfWeek = 4)
INSERT INTO MenuItems (Name, Type, MealType, DayOfWeek, IsActive) VALUES
('Idli Sambar', 'Veg', 'Breakfast', 4, TRUE),
('Chicken Sausage', 'NonVeg', 'Breakfast', 4, TRUE),
('Vegetable Biryani', 'Veg', 'Lunch', 4, TRUE),
('Egg Curry', 'NonVeg', 'Lunch', 4, TRUE),
('Palak Paneer', 'Veg', 'Dinner', 4, TRUE),
('Prawn Curry', 'NonVeg', 'Dinner', 4, TRUE);

-- Friday (DayOfWeek = 5)
INSERT INTO MenuItems (Name, Type, MealType, DayOfWeek, IsActive) VALUES
('Dosa with Chutney', 'Veg', 'Breakfast', 5, TRUE),
('Chicken Cutlet', 'NonVeg', 'Breakfast', 5, TRUE),
('Paneer Dosa', 'Veg', 'Lunch', 5, TRUE),
('Mutton Biryani', 'NonVeg', 'Lunch', 5, TRUE),
('Malai Kofta', 'Veg', 'Dinner', 5, TRUE),
('Chicken Wings', 'NonVeg', 'Dinner', 5, TRUE);

-- Saturday (DayOfWeek = 6)
INSERT INTO MenuItems (Name, Type, MealType, DayOfWeek, IsActive) VALUES
('Bread Omelette', 'NonVeg', 'Breakfast', 6, TRUE),
('Vegetable Sandwich', 'Veg', 'Breakfast', 6, TRUE),
('Kadhi Pakora', 'Veg', 'Lunch', 6, TRUE),
('Chicken Shawarma', 'NonVeg', 'Lunch', 6, TRUE),
('Paneer Tikka', 'Veg', 'Dinner', 6, TRUE),
('Chicken Alfredo', 'NonVeg', 'Dinner', 6, TRUE);

-- Create indexes for better query performance
CREATE INDEX idx_bookings_phone ON Bookings(Phone);
CREATE INDEX idx_bookings_status ON Bookings(Status);
CREATE INDEX idx_menu_items_day ON MenuItems(DayOfWeek);

-- Verify data
SELECT 'Plans inserted:' AS Info, COUNT(*) AS Count FROM Plans;
SELECT 'Menu items inserted:' AS Info, COUNT(*) AS Count FROM MenuItems;