
import { useEffect, useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { getProjects } from '../api/projectsApi';
import ProjectCard from '../components/ProjectCard';
import StatusMessage from '../components/StatusMessage';
import { useAuth } from '../context/AuthContext';

export default function ProjectsPage() {
  const [projects, setProjects] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const { hasRole } = useAuth();
  const location = useLocation();
  const navigate = useNavigate();

  const [successMessage] = useState(location.state?.success || '');
  const canEdit = hasRole('Editor') || hasRole('Admin');

  useEffect(() => {
    const controller = new AbortController();

    async function loadProjects() {
      setLoading(true);
      setError('');

      try {
        const data = await getProjects(controller.signal);
        setProjects(data || []);
      } catch (err) {
        if (err.name !== 'AbortError') {
          setError(err.message || 'Projecten konden niet worden geladen.');
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadProjects();

    return () => controller.abort();
  }, []);

  useEffect(() => {
    if (location.state?.success) {
      navigate(location.pathname, {
        replace: true,
        state: null,
      });
    }
  }, [location.state, location.pathname, navigate]);

  return (
    <section>
      <div className="page-heading">
        <div>
          <h1>Mijn projecten</h1>
          <p>Bekijk de projecten die ik heb gemaakt.</p>
        </div>

        {canEdit && (
          <Link className="primary-link" to="/projects/new">
            Nieuw project
          </Link>
        )}
      </div>

      {successMessage && (
        <StatusMessage type="success" message={successMessage} />
      )}

      {loading && (
        <StatusMessage type="loading" message="Bezig met laden..." />
      )}

      {error && (
        <StatusMessage type="error" message={error} />
      )}

      {!loading && !error && projects.length === 0 && (
        <StatusMessage
          type="empty"
          message="Er zijn nog geen projecten."
        />
      )}

      {!loading && !error && projects.length > 0 && (
        <div className="card-grid">
          {projects.map((project) => (
            <ProjectCard key={project.id} project={project} />
          ))}
        </div>
      )}
    </section>
  );
}
