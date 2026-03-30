import React, { useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useApp } from '../context/AppContext';
import { api } from '../services/api';
import MenuCard from '../components/MenuCard';
import PlanCard from '../components/PlanCard';
import BookingForm from '../components/BookingForm';

function Home() {
  const { state, dispatch } = useApp();
  const [activeDay, setActiveDay] = React.useState(0);
  const [activeTab, setActiveTab] = React.useState('Breakfast');

  useEffect(() => {
    loadInitialData();
  }, []);

  const loadInitialData = async () => {
    try {
      dispatch({ type: 'SET_LOADING', payload: true });
      const [plans, menu] = await Promise.all([api.getPlans(), api.getMenu()]);
      dispatch({ type: 'SET_PLANS', payload: plans });
      dispatch({ type: 'SET_MENU', payload: menu });
    } catch (err) {
      dispatch({ type: 'SET_ERROR', payload: err.message });
    } finally {
      dispatch({ type: 'SET_LOADING', payload: false });
    }
  };

  const handleSelectPlan = (plan) => {
    localStorage.setItem('selectedPlan', JSON.stringify(plan));
    dispatch({ type: 'SELECT_PLAN', payload: plan });
  };

  const scrollToBooking = () => {
    document.getElementById('booking')?.scrollIntoView({ behavior: 'smooth' });
  };

  return (
    <div className="home-page">
      <section className="hero">
        <div className="hero-content">
          <h1>Delicious Meals, Delivered Daily</h1>
          <p>Subscribe to our monthly meal plans and enjoy healthy, home-cooked food every day</p>
          <div className="hero-buttons">
            <button onClick={scrollToBooking} className="btn btn-primary btn-lg">
              Book Now
            </button>
            <Link to="/menu" className="btn btn-outline btn-lg">
              View Menu
            </Link>
          </div>
        </div>
      </section>

      <section className="section">
        <div className="container">
          <div className="section-header">
            <h2>This Week's Menu</h2>
            <Link to="/menu" className="btn btn-outline">View Full Menu</Link>
          </div>

          <div className="day-selector">
            {state.menu?.days.map((day, index) => (
              <button
                key={index}
                className={`day-btn ${activeDay === index ? 'active' : ''}`}
                onClick={() => setActiveDay(index)}
              >
                {day.dayName.substring(0, 3)}
              </button>
            ))}
          </div>

          {state.menu && (
            <div className="menu-grid">
              <MenuCard
                day={state.menu.days[activeDay]}
                activeTab={activeTab}
                setActiveTab={setActiveTab}
              />
            </div>
          )}
        </div>
      </section>

      <section className="section section-alt">
        <div className="container">
          <div className="section-header">
            <h2>Choose Your Plan</h2>
            <Link to="/plans" className="btn btn-outline">View All Plans</Link>
          </div>

          <div className="plans-grid">
            {state.plans.map((plan) => (
              <PlanCard
                key={plan.id}
                plan={plan}
                isSelected={state.selectedPlan?.id === plan.id}
                onSelect={() => handleSelectPlan(plan)}
              />
            ))}
          </div>
        </div>
      </section>

      <section className="section" id="booking">
        <div className="container">
          <div className="booking-section">
            <BookingForm />
            {state.selectedPlan && (
              <div className="booking-summary">
                <h3>Selected Plan Summary</h3>
                <div className="summary-card">
                  <p className="summary-plan">{state.selectedPlan.name}</p>
                  <p className="summary-price">₹{state.selectedPlan.price.toLocaleString()}/month</p>
                  <p className="summary-desc">{state.selectedPlan.description}</p>
                </div>
              </div>
            )}
          </div>
        </div>
      </section>

      <section className="section section-alt features-section">
        <div className="container">
          <h2>Why Choose MealPlan?</h2>
          <div className="features-grid">
            <div className="feature-card">
              <div className="feature-icon">🍳</div>
              <h3>Fresh Ingredients</h3>
              <p>We use only the freshest ingredients sourced daily</p>
            </div>
            <div className="feature-card">
              <div className="feature-icon">🚚</div>
              <h3>Daily Delivery</h3>
              <p>Hot meals delivered right to your doorstep</p>
            </div>
            <div className="feature-card">
              <div className="feature-icon">🥗</div>
              <h3>Balanced Nutrition</h3>
              <p>Carefully curated menus for a healthy lifestyle</p>
            </div>
            <div className="feature-card">
              <div className="feature-icon">⭐</div>
              <h3>Flexible Plans</h3>
              <p>Choose the plan that fits your needs</p>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}

export default Home;
