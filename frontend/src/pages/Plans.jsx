import React, { useEffect } from 'react';
import { useApp } from '../context/AppContext';
import { api } from '../services/api';
import PlanCard from '../components/PlanCard';
import BookingForm from '../components/BookingForm';
import { Link } from 'react-router-dom';

function Plans() {
  const { state, dispatch } = useApp();

  useEffect(() => {
    if (state.plans.length === 0) {
      loadPlans();
    }
  }, []);

  const loadPlans = async () => {
    try {
      dispatch({ type: 'SET_LOADING', payload: true });
      const data = await api.getPlans();
      dispatch({ type: 'SET_PLANS', payload: data });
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

  if (state.loading) {
    return (
      <div className="loading-container">
        <div className="spinner"></div>
        <p>Loading plans...</p>
      </div>
    );
  }

  return (
    <div className="plans-page">
      <div className="page-header">
        <h1>Subscription Plans</h1>
        <p>Choose the perfect meal plan for your lifestyle and budget</p>
      </div>

      <div className="container">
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

        <div className="booking-section" id="booking">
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

        <div className="plan-cta">
          <p>Have questions? <Link to="/menu">View our menu</Link> or contact us for custom plans.</p>
        </div>
      </div>
    </div>
  );
}

export default Plans;
