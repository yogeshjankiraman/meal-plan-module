import React, { useState, useEffect } from 'react';
import { api } from '../services/api';
import { useApp } from '../context/AppContext';

function BookingForm({ onSuccess }) {
  const { state } = useApp();
  const [formData, setFormData] = useState({
    name: '',
    phone: '',
    startDate: '',
    mealPreference: '',
  });
  const [errors, setErrors] = useState({});
  const [submitting, setSubmitting] = useState(false);
  const [submitError, setSubmitError] = useState(null);
  const [success, setSuccess] = useState(false);

  const validateField = (name, value) => {
    switch (name) {
      case 'name':
        if (!value.trim()) return 'Name is required';
        if (value.trim().length < 2) return 'Name must be at least 2 characters';
        return null;
      case 'phone':
        if (!value) return 'Phone number is required';
        if (!/^\d{10}$/.test(value)) return 'Phone number must be exactly 10 digits';
        return null;
      case 'startDate':
        if (!value) return 'Start date is required';
        const selectedDate = new Date(value);
        const today = new Date();
        today.setHours(0, 0, 0, 0);
        if (selectedDate < today) return 'Start date must be today or in the future';
        return null;
      default:
        return null;
    }
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
    
    const error = validateField(name, value);
    setErrors((prev) => ({ ...prev, [name]: error }));
  };

  const handleBlur = (e) => {
    const { name, value } = e.target;
    const error = validateField(name, value);
    setErrors((prev) => ({ ...prev, [name]: error }));
  };

  const validateForm = () => {
    const newErrors = {};
    Object.keys(formData).forEach((key) => {
      if (key !== 'mealPreference') {
        const error = validateField(key, formData[key]);
        if (error) newErrors[key] = error;
      }
    });
    return newErrors;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    
    const formErrors = validateForm();
    if (Object.keys(formErrors).length > 0) {
      setErrors(formErrors);
      return;
    }

    if (!state.selectedPlan) {
      setSubmitError('Please select a plan first');
      return;
    }

    try {
      setSubmitting(true);
      setSubmitError(null);
      
      const bookingData = {
        name: formData.name.trim(),
        phone: formData.phone,
        planId: state.selectedPlan.id,
        startDate: formData.startDate,
        mealPreference: formData.mealPreference || null,
      };

      const booking = await api.createBooking(bookingData);
      setSuccess(true);
      setFormData({ name: '', phone: '', startDate: '', mealPreference: '' });
      
      if (onSuccess) {
        onSuccess(booking);
      }
    } catch (err) {
      setSubmitError(err.message);
    } finally {
      setSubmitting(false);
    }
  };

  const getTodayDate = () => {
    return new Date().toISOString().split('T')[0];
  };

  return (
    <div className="booking-form-container">
      <h2>Book Your Plan</h2>
      
      {success && (
        <div className="alert alert-success">
          <span className="alert-icon">✓</span>
          Booking successful! We'll contact you shortly.
          <button onClick={() => setSuccess(false)} className="alert-close">×</button>
        </div>
      )}

      {submitError && (
        <div className="alert alert-error">
          <span className="alert-icon">!</span>
          {submitError}
          <button onClick={() => setSubmitError(null)} className="alert-close">×</button>
        </div>
      )}

      <form onSubmit={handleSubmit} className="booking-form">
        <div className="form-group">
          <label htmlFor="name">Full Name *</label>
          <input
            type="text"
            id="name"
            name="name"
            value={formData.name}
            onChange={handleChange}
            onBlur={handleBlur}
            className={`form-input ${errors.name ? 'error' : ''}`}
            placeholder="Enter your full name"
          />
          {errors.name && <span className="error-message">{errors.name}</span>}
        </div>

        <div className="form-group">
          <label htmlFor="phone">Phone Number *</label>
          <input
            type="tel"
            id="phone"
            name="phone"
            value={formData.phone}
            onChange={handleChange}
            onBlur={handleBlur}
            className={`form-input ${errors.phone ? 'error' : ''}`}
            placeholder="10-digit phone number"
            maxLength={10}
          />
          {errors.phone && <span className="error-message">{errors.phone}</span>}
        </div>

        <div className="form-group">
          <label htmlFor="startDate">Start Date *</label>
          <input
            type="date"
            id="startDate"
            name="startDate"
            value={formData.startDate}
            onChange={handleChange}
            onBlur={handleBlur}
            min={getTodayDate()}
            className={`form-input ${errors.startDate ? 'error' : ''}`}
          />
          {errors.startDate && <span className="error-message">{errors.startDate}</span>}
        </div>

        <div className="form-group">
          <label htmlFor="mealPreference">Meal Preference</label>
          <select
            id="mealPreference"
            name="mealPreference"
            value={formData.mealPreference}
            onChange={handleChange}
            className="form-input"
          >
            <option value="">No preference</option>
            <option value="Veg">Vegetarian</option>
            <option value="NonVeg">Non-Vegetarian</option>
          </select>
        </div>

        <button
          type="submit"
          className="btn btn-primary btn-full"
          disabled={submitting || !state.selectedPlan}
        >
          {submitting ? (
            <>
              <span className="spinner-small"></span>
              Processing...
            </>
          ) : (
            'Subscribe / Book Plan'
          )}
        </button>

        {!state.selectedPlan && (
          <p className="form-hint">Please select a plan above first</p>
        )}
      </form>
    </div>
  );
}

export default BookingForm;
