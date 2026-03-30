import React, { useEffect } from 'react';
import { useApp } from '../context/AppContext';
import { api } from '../services/api';
import MenuCard from '../components/MenuCard';
import { Link } from 'react-router-dom';

function Menu() {
  const { state, dispatch } = useApp();
  const [activeDay, setActiveDay] = React.useState(0);
  const [activeTab, setActiveTab] = React.useState('Breakfast');

  useEffect(() => {
    if (!state.menu) {
      loadMenu();
    }
  }, []);

  const loadMenu = async () => {
    try {
      dispatch({ type: 'SET_LOADING', payload: true });
      const data = await api.getMenu();
      dispatch({ type: 'SET_MENU', payload: data });
    } catch (err) {
      dispatch({ type: 'SET_ERROR', payload: err.message });
    } finally {
      dispatch({ type: 'SET_LOADING', payload: false });
    }
  };

  if (state.loading) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
        <p>Loading menu...</p>
      </div>
    );
  }

  if (state.error) {
    return (
      <div className="error-container">
        <p>Error: {state.error}</p>
        <button onClick={loadMenu} className="btn btn-primary">Retry</button>
      </div>
    );
  }

  return (
    <div className="menu-page">
      <div className="page-header">
        <h1>Weekly Menu</h1>
        <p>Fresh, delicious meals prepared daily with quality ingredients</p>
        <Link to="/#booking" className="btn btn-primary">Book Now</Link>
      </div>

      <div className="container">
        <div className="day-selector">
          {state.menu?.days.map((day, index) => (
            <button
              key={index}
              className={`day-btn ${activeDay === index ? 'active' : ''}`}
              onClick={() => setActiveDay(index)}
            >
              <span className="day-name">{day.dayName.substring(0, 3)}</span>
              <span className="day-date">{new Date(day.date).getDate()}</span>
            </button>
          ))}
        </div>

        <div className="menu-grid">
          <MenuCard
            day={state.menu.days[activeDay]}
            activeTab={activeTab}
            setActiveTab={setActiveTab}
          />
        </div>

        <div className="menu-legend">
          <span className="legend-item"><span className="veg-badge">🥬 Veg</span></span>
          <span className="legend-item"><span className="nonveg-badge">🍖 Non-Veg</span></span>
        </div>
      </div>
    </div>
  );
}

export default Menu;
