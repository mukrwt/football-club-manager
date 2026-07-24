import { createContext, useContext, useState } from 'react';
import { login as apiLogin } from '../api/endpoints';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => {
    const stored = localStorage.getItem('user');
    return stored ? JSON.parse(stored) : null;
  });

  const login = async (username, password) => {
    const data = await apiLogin(username, password);
    // data: { token, username, firstName, lastName, role }
    localStorage.setItem('token', data.token);
    const userInfo = {
      username: data.username,
      firstName: data.firstName,
      lastName: data.lastName,
      role: data.role, // "Manager" or "SuperManager"
    };
    localStorage.setItem('user', JSON.stringify(userInfo));
    setUser(userInfo);
    return userInfo;
  };

  const logout = () => {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    setUser(null);
  };

  const isSuperManager = user?.role === 'SuperManager';

  return (
    <AuthContext.Provider value={{ user, login, logout, isSuperManager }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error('useAuth must be used within AuthProvider');
  return ctx;
}
