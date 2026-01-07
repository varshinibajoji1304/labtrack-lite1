const API_BASE_URL = '/api';

const getAuthHeaders = () => ({
  'Content-Type': 'application/json',
  'Authorization': `Bearer ${localStorage.getItem('token')}`,
});

export const queryChatbot = async (query) => {
  const response = await fetch(`${API_BASE_URL}/chatbot/query`, {
    method: 'POST',
    headers: getAuthHeaders(),
    body: JSON.stringify({ query }),
  });

  const data = await response.json();

  if (response.ok) {
    return { success: true, data: data.response };
  } else {
    return { success: false, message: data.message || 'Failed to query chatbot' };
  }
};
