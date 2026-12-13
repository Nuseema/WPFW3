
import { Link, NavLink, Outlet, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function Layout() {
  const { user, loading, logout, hasRole } = useAuth();
  const navigate = useNavigate();

  async function handleLogout() {
    try {
      await logout();
      navigate('/login');
    } catch (error) {
      console.error('Uitloggen mislukt:', error);
    }
  }

  const canEdit = hasRole('Editor') || hasRole('Admin');
  const userRoles = user?.roles?.join(', ') || 'Geen rol';

  return (
    <div className="app">
      <header className="site-header">
        <Link to="/projects" className="logo">
          Mijn Portfolio
        </Link>

        <nav className="navigation">
          <NavLink to="/projects">Projecten</NavLink>
          <NavLink to="/blogposts">Blogposts</NavLink>

          {canEdit && (
            <>
              <NavLink to="/projects/new">Nieuw project</NavLink>
              <NavLink to="/blogposts/new">Nieuwe blogpost</NavLink>
            </>
          )}
        </nav>

        <div className="auth-navigation">
          {loading ? (
            <span>Laden...</span>
          ) : user ? (
            <>
              <span>
                {user.email} ({userRoles})
              </span>

              <button onClick={handleLogout}>
                Uitloggen
              </button>
            </>
          ) : (
            <>
              <Link to="/login">Inloggen</Link>
              <Link to="/register">Registreren</Link>
            </>
          )}
        </div>
      </header>

      <main className="main-content">
        <Outlet />
      </main>

      <footer className="site-footer">
        <p>Mijn Portfolio – React & ASP.NET Core</p>
      </footer>
    </div>
  );
}
