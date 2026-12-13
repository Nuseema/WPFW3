
import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { register } from '../api/authApi';

export default function RegisterPage() {
  const navigate = useNavigate();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  async function handleSubmit(event) {
    event.preventDefault();
    setError('');
    setLoading(true);

    try {
      await register(email, password);

      navigate('/login', {
        state: {
          message: 'Account aangemaakt. U heeft de rol Gast.',
        },
      });
    } catch (err) {
      const messages = [];

      if (err.errors && !Array.isArray(err.errors)) {
        Object.values(err.errors).forEach((fieldErrors) => {
          if (Array.isArray(fieldErrors)) {
            messages.push(...fieldErrors);
          } else {
            messages.push(fieldErrors);
          }
        });
      } else if (Array.isArray(err.errors)) {
        messages.push(...err.errors);
      }

      if (err.message) {
        messages.push(err.message);
      }

      setError(messages.join(' ') || 'Registreren is mislukt. Probeer het opnieuw.');
    } finally {
      setLoading(false);
    }
  }

  return (
    <section className="form-page">
      <h1>Registreren</h1>
      <p>Maak een account aan. Je krijgt automatisch de rol Gast.</p>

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
          autoComplete="new-password"
          required
        />

        {error && (
          <p className="error-message" role="alert">
            {error}
          </p>
        )}

        <button type="submit" disabled={loading}>
          {loading ? 'Account aanmaken...' : 'Registreren'}
        </button>
      </form>

      <p>
        Heb je al een account? <Link to="/login">Inloggen</Link>
      </p>
    </section>
  );
}
