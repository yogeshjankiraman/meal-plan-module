import React from 'react';
import { useApp } from '../context/AppContext';

function PlanCard({ plan, isSelected, onSelect }) {
  const features = {
    1: ['Daily breakfast included', 'Lunch & dinner', 'Standard menu', 'Basic variety'],
    2: ['Premium breakfast', 'Balanced nutrition', 'Extended menu', 'Health-focused options'],
    3: ['Gourmet breakfast', 'Premium menu', 'Max variety', 'Priority delivery', 'Special requests'],
  };

  return (
    <div className={`plan-card ${isSelected ? 'selected' : ''}`} onClick={onSelect}>
      <div className="plan-header">
        <h3 className="plan-name">{plan.name}</h3>
        <div className="plan-price">
          <span className="currency">₹</span>
          <span className="amount">{plan.price.toLocaleString()}</span>
          <span className="period">/month</span>
        </div>
      </div>

      <p className="plan-description">{plan.description}</p>

      <ul className="plan-features">
        {features[plan.id]?.map((feature, index) => (
          <li key={index}>
            <span className="check-icon">✓</span>
            {feature}
          </li>
        ))}
      </ul>

      <button
        className={`btn ${isSelected ? 'btn-selected' : 'btn-outline'}`}
        onClick={onSelect}
      >
        {isSelected ? '✓ Selected' : 'Select Plan'}
      </button>
    </div>
  );
}

export default PlanCard;
