const API_BASE = 'http://localhost:5000/api';

async function handleResponse(response) {
  const data = await response.json();
  if (!response.ok) {
    throw new Error(data.error || data.message || 'Something went wrong');
  }
  return data;
}

export const api = {
  async getPlans() {
    const response = await fetch(`${API_BASE}/menus/plans`);
    return handleResponse(response);
  },

  async getMenu() {
    const response = await fetch(`${API_BASE}/menus`);
    return handleResponse(response);
  },

  async getBookings() {
    const response = await fetch(`${API_BASE}/bookings`);
    return handleResponse(response);
  },

  async createBooking(bookingData) {
    const response = await fetch(`${API_BASE}/bookings`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(bookingData),
    });
    return handleResponse(response);
  },

  async updateBookingStatus(id, status) {
    const response = await fetch(`${API_BASE}/bookings/${id}/status`, {
      method: 'PATCH',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({ status }),
    });
    return handleResponse(response);
  },
};
