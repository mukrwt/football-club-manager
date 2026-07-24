import axios from 'axios';

// Change this if your backend runs on a different port (check launchSettings.json)
export const API_BASE_URL = 'https://localhost:5081/api';

const client = axios.create({
  baseURL: API_BASE_URL,
});

// Attach the JWT token (if we have one) to every outgoing request
client.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// If the token is invalid/expired, the API returns 401 - bounce back to login
client.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

export default client;
