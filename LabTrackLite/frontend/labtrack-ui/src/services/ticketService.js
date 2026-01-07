const API_BASE_URL = '/api';

const getAuthHeaders = () => ({
  'Content-Type': 'application/json',
  'Authorization': `Bearer ${localStorage.getItem('token')}`,
});

export const getTickets = async (page = 1, pageSize = 10) => {
  const response = await fetch(`${API_BASE_URL}/tickets?page=${page}&pageSize=${pageSize}`, {
    headers: getAuthHeaders(),
  });

  const data = await response.json();

  if (response.ok) {
    return { success: true, data };
  } else {
    return { success: false, message: data.message || 'Failed to fetch tickets' };
  }
};

export const getTicketById = async (id) => {
  const response = await fetch(`${API_BASE_URL}/tickets/${id}`, {
    headers: getAuthHeaders(),
  });

  const data = await response.json();

  if (response.ok) {
    return { success: true, data };
  } else {
    return { success: false, message: data.message || 'Failed to fetch ticket' };
  }
};

export const createTicket = async (ticket) => {
  const response = await fetch(`${API_BASE_URL}/tickets`, {
    method: 'POST',
    headers: getAuthHeaders(),
    body: JSON.stringify(ticket),
  });

  const data = await response.json();

  if (response.ok) {
    return { success: true, data };
  } else {
    return { success: false, message: data.message || 'Failed to create ticket' };
  }
};

export const updateTicket = async (id, ticket) => {
  const response = await fetch(`${API_BASE_URL}/tickets/${id}`, {
    method: 'PUT',
    headers: getAuthHeaders(),
    body: JSON.stringify(ticket),
  });

  const data = await response.json();

  if (response.ok) {
    return { success: true, data };
  } else {
    return { success: false, message: data.message || 'Failed to update ticket' };
  }
};

export const deleteTicket = async (id) => {
  const response = await fetch(`${API_BASE_URL}/tickets/${id}`, {
    method: 'DELETE',
    headers: getAuthHeaders(),
  });

  if (response.ok) {
    return { success: true };
  } else {
    const data = await response.json();
    return { success: false, message: data.message || 'Failed to delete ticket' };
  }
};

export const getComments = async (ticketId) => {
  const response = await fetch(`${API_BASE_URL}/tickets/${ticketId}/comments`, {
    headers: getAuthHeaders(),
  });

  const data = await response.json();

  if (response.ok) {
    return { success: true, data };
  } else {
    return { success: false, message: data.message || 'Failed to fetch comments' };
  }
};

export const addComment = async (ticketId, comment) => {
  const response = await fetch(`${API_BASE_URL}/tickets/${ticketId}/comments`, {
    method: 'POST',
    headers: getAuthHeaders(),
    body: JSON.stringify(comment),
  });

  const data = await response.json();

  if (response.ok) {
    return { success: true, data };
  } else {
    return { success: false, message: data.message || 'Failed to add comment' };
  }
};
