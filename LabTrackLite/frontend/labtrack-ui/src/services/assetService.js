const API_BASE_URL = '/api';

const getAuthHeaders = () => ({
  'Content-Type': 'application/json',
  'Authorization': `Bearer ${localStorage.getItem('token')}`,
});

export const getAssets = async (page = 1, pageSize = 10) => {
  const response = await fetch(`${API_BASE_URL}/assets?page=${page}&pageSize=${pageSize}`, {
    headers: getAuthHeaders(),
  });

  const data = await response.json();

  if (response.ok) {
    return { success: true, data };
  } else {
    return { success: false, message: data.message || 'Failed to fetch assets' };
  }
};

export const getAssetById = async (id) => {
  const response = await fetch(`${API_BASE_URL}/assets/${id}`, {
    headers: getAuthHeaders(),
  });

  const data = await response.json();

  if (response.ok) {
    return { success: true, data };
  } else {
    return { success: false, message: data.message || 'Failed to fetch asset' };
  }
};

export const createAsset = async (asset) => {
  const response = await fetch(`${API_BASE_URL}/assets`, {
    method: 'POST',
    headers: getAuthHeaders(),
    body: JSON.stringify(asset),
  });

  const data = await response.json();

  if (response.ok) {
    return { success: true, data };
  } else {
    return { success: false, message: data.message || 'Failed to create asset' };
  }
};

export const updateAsset = async (id, asset) => {
  const response = await fetch(`${API_BASE_URL}/assets/${id}`, {
    method: 'PUT',
    headers: getAuthHeaders(),
    body: JSON.stringify(asset),
  });

  const data = await response.json();

  if (response.ok) {
    return { success: true, data };
  } else {
    return { success: false, message: data.message || 'Failed to update asset' };
  }
};

export const deleteAsset = async (id) => {
  const response = await fetch(`${API_BASE_URL}/assets/${id}`, {
    method: 'DELETE',
    headers: getAuthHeaders(),
  });

  if (response.ok) {
    return { success: true };
  } else {
    const data = await response.json();
    return { success: false, message: data.message || 'Failed to delete asset' };
  }
};
