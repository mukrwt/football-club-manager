import { Navigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function ProtectedRoute({ children, requireSuperManager = false }) {
  const { user, isSuperManager } = useAuth();

  if (!user) {
    return <Navigate to="/login" replace />;
  }

  if (requireSuperManager && !isSuperManager) {
    return <Navigate to="/clubs" replace />;
  }

  return children;
}
