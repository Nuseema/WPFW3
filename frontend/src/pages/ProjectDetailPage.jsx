
import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';

import { getProject, deleteProject } from '../api/projectsApi';
import StatusMessage from '../components/StatusMessage';
import ConfirmDelete from '../components/ConfirmDelete';
import { useAuth } from '../context/AuthContext';

export default function ProjectDetailPage() {
  const { id } = useParams();
  const navigate = useNavigate();

  const [project, setProject] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [showDeleteConfirmation, setShowDeleteConfirmation] = useState(false);
  const [deleting, setDeleting] = useState(false);

  const { hasRole } = useAuth();
  const canEdit = hasRole('Editor') || hasRole('Admin');

  useEffect(() => {
    const controller = new AbortController();

    async function loadProject() {
      setLoading(true);
      setProject(null);
      setError('');

      try {
        const data = await getProject(id, controller.signal);
        setProject(data);
      } catch (err) {
        if (err.name !== 'AbortError') {
          setError(
            err.status === 404
              ? 'Dit project bestaat niet.'
              : err.message || 'Project kon niet worden geladen.'
          );
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadProject();

    return () => controller.abort();
  }, [id]);

  async function handleDelete() {
    setDeleting(true);
    setError('');

    try {
      await deleteProject(id);

      navigate('/projects', {
        state: {
          success: 'Project verwijderd.',
        },
      });
    } catch (err) {
      setError(err.message || 'Project verwijderen is mislukt.');
      setDeleting(false);
      setShowDeleteConfirmation(false);
    }
  }

  if (loading) {
    return <StatusMessage type="loading" message="Bezig met laden..." />;
  }

  if (error && !project) {
    return (
      <section>
        <StatusMessage type="error" message={error} />
        <Link to="/projects">Terug naar projecten</Link>
      </section>
    );
  }

  if (!project) {
    return <StatusMessage type="error" message="Project niet gevonden." />;
  }

  return (
    <article className="detail-page">
      <Link to="/projects">← Terug naar projecten</Link>

      <h1>{project.titel}</h1>

      {project.categorie && (
        <p className="category">{project.categorie}</p>
      )}

      <p className="detail-description">{project.beschrijving}</p>

      {project.datum && (
        <p>
          Datum: {new Date(project.datum).toLocaleDateString('nl-NL')}
        </p>
      )}

      {project.gitHubUrl && (
        <p>
          <a href={project.gitHubUrl} target="_blank" rel="noreferrer">
            Bekijk op GitHub
          </a>
        </p>
      )}

      {error && (
        <StatusMessage type="error" message={error} />
      )}

      {canEdit && (
        <div className="button-group">
          <Link
            className="primary-link"
            to={`/projects/${project.id}/edit`}
          >
            Project bewerken
          </Link>

          <button
            type="button"
            className="button-danger"
            onClick={() => setShowDeleteConfirmation(true)}
            disabled={deleting}
          >
            Project verwijderen
          </button>
        </div>
      )}

      {showDeleteConfirmation && (
        <ConfirmDelete
          onConfirm={handleDelete}
          onCancel={() => setShowDeleteConfirmation(false)}
        />
      )}

      {deleting && (
        <StatusMessage
          type="loading"
          message="Project wordt verwijderd..."
        />
      )}
    </article>
  );
}
