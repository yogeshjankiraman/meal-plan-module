import React, { useState, useEffect } from 'react';
import { api } from '../services/api';

function MenuCard({ day, activeTab, setActiveTab }) {
  const meals = {
    Breakfast: day.breakfast,
    Lunch: day.lunch,
    Dinner: day.dinner,
  };

  const currentItems = meals[activeTab] || [];

  return (
    <div className="menu-card">
      <div className="menu-card-header">
        <h3>{day.dayName}</h3>
        <p className="menu-date">{new Date(day.date).toLocaleDateString('en-IN', { day: 'numeric', month: 'short' })}</p>
      </div>
      
      <div className="meal-tabs">
        {['Breakfast', 'Lunch', 'Dinner'].map((meal) => (
          <button
            key={meal}
            className={`meal-tab ${activeTab === meal ? 'active' : ''}`}
            onClick={() => setActiveTab(meal)}
          >
            {meal}
          </button>
        ))}
      </div>

      <div className="menu-items">
        {currentItems.length > 0 ? (
          currentItems.map((item) => (
            <div key={item.id} className="menu-item">
              <span className="menu-item-name">{item.name}</span>
              <span className={`food-badge ${item.type === 'Veg' ? 'veg' : 'nonveg'}`}>
                {item.type === 'Veg' ? '🥬' : '🍖'} {item.type}
              </span>
            </div>
          ))
        ) : (
          <p className="no-items">No items available</p>
        )}
      </div>
    </div>
  );
}

function Menu() {
  const [menu, setMenu] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [activeDay, setActiveDay] = useState(0);
  const [activeTab, setActiveTab] = useState('Breakfast');

  useEffect(() => {
    loadMenu();
  }, []);

  const loadMenu = async () => {
    try {
      setLoading(true);
      const data = await api.getMenu();
      setMenu(data);
      setError(null);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
        <p>Loading menu...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="error-container">
        <p>Error loading menu: {error}</p>
        <button onClick={loadMenu} className="btn btn-primary">Retry</button>
      </div>
    );
  }

  return (
    <div className="menu-page">
      <div className="page-header">
        <h1>Weekly Menu</h1>
        <p>Fresh, delicious meals prepared daily</p>
      </div>

      <div className="day-selector">
        {menu?.days.map((day, index) => (
          <button
            key={index}
            className={`day-btn ${activeDay === index ? 'active' : ''}`}
            onClick={() => setActiveDay(index)}
          >
            {day.dayName.substring(0, 3)}
          </button>
        ))}
      </div>

      <div className="menu-grid">
        <MenuCard
          day={menu.days[activeDay]}
          activeTab={activeTab}
          setActiveTab={setActiveTab}
        />
      </div>
    </div>
  );
}

export default Menu;
