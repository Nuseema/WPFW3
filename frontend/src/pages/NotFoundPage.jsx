
import { Link } from 'react-router-dom';

export default function NotFoundPage() {
  return (
    <section className="not-found-page">
      <h1>404 – Pagina niet gevonden</h1>
      <p>Sorry, de pagina die je zoekt bestaat niet.</p>

      <Link to="/projects" className="primary-link">
        Terug naar de projecten
      </Link>
    </section>
  );
}
