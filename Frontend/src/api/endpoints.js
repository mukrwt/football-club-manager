import client from './client';

// ---------- Auth ----------
export const login = (username, password) =>
  client.post('/auth/login', { username, password }).then((res) => res.data);

export const registerUser = (payload) =>
  client.post('/auth/register', payload).then((res) => res.data);

export const getUsers = () =>
  client.get('/auth/users').then((res) => res.data);

// ---------- Clubs ----------
export const getClubs = () =>
  client.get('/clubs').then((res) => res.data);

export const getClub = (id) =>
  client.get(`/clubs/${id}`).then((res) => res.data);

export const createClub = (payload) =>
  client.post('/clubs', payload).then((res) => res.data);

export const updateClub = (id, payload) =>
  client.put(`/clubs/${id}`, payload).then((res) => res.data);

export const deleteClub = (id) =>
  client.delete(`/clubs/${id}`).then((res) => res.data);

// ---------- Players ----------
export const getPlayers = (clubId) =>
  client.get('/players', { params: clubId ? { clubId } : {} }).then((res) => res.data);

export const getPlayer = (id) =>
  client.get(`/players/${id}`).then((res) => res.data);

export const createPlayer = (payload) =>
  client.post('/players', payload).then((res) => res.data);

export const updatePlayer = (id, payload) =>
  client.put(`/players/${id}`, payload).then((res) => res.data);

export const deletePlayer = (id) =>
  client.delete(`/players/${id}`).then((res) => res.data);

// ---------- Lookups ----------
export const getCountries = () =>
  client.get('/countries').then((res) => res.data);

export const getPositions = () =>
  client.get('/positions').then((res) => res.data);

export const getPositionGroups = () =>
  client.get('/position-groups').then((res) => res.data);
