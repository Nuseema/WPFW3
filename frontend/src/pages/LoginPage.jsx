
import { useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const successMessage = location.state?.message || '';

  async function handleSubmit(event) {
    event.preventDefault();
    setError('');
    setLoading(true);

    try {
      await login(email, password);
      navigate('/projects');
    } catch (err) {
      if (err.status === 401) {
        setError('E-mailadres of wachtwoord klopt niet.');
      } else {
        setError(err.message || 'Inloggen is mislukt. Probeer het opnieuw.');
      }
    } finally {
      setLoading(false);
    }
  }

  return (
    <section className="form-page">
      <h1>Inloggen</h1>
      <p>Log in om toegang te krijgen tot je account.</p>

      {successMessage && (
        <p className="success-message" role="status">
          {successMessage}
        </p>
      )}

      <form onSubmit={handleSubmit} className="content-form">
        <label htmlFor="email">E-mailadres</label>
        <input
          id="email"
          type="email"
          value={email}
          onChange={(event) => setEmail(event.target.value)}
          autoComplete="email"
          required
        />

        <label htmlFor="password">Wachtwoord</label>
        <input
          id="password"
          type="password"
          value={password}
          onChange={(event) => setPassword(event.target.value)}
          autoComplete="current-password"
          required
        />

        {error && (
          <p className="error-message" role="alert">
            {error}
          </p>
        )}

        <button type="submit" disabled={loading}>
          {loading ? 'Bezig met inloggen...' : 'Inloggen'}
        </button>
      </form>

      <p>
        Nog geen account? <Link to="/register">Registreren</Link>
      </p>
    </section>
  );
}
