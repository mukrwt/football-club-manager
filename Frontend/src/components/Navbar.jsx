import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function Navbar() {
  const { user, logout, isSuperManager } = useAuth();
  const navigate = useNavigate();

  if (!user) return null;

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <nav className="navbar">
      <div className="navbar-left">
        <span className="brand">⚽ Club Manager</span>
        <Link to="/clubs">Clubs</Link>
        <Link to="/players">Players</Link>
        {isSuperManager && <Link to="/users">Users</Link>}
      </div>
      <div className="navbar-right">
        <span className="user-info">
          {user.firstName} {user.lastName} ({user.role})
        </span>
        <button onClick={handleLogout}>Log out</button>
      </div>
    </nav>
  );
}
