
import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { createProject, getProject, updateProject } from '../api/projectsApi';
import ProjectForm from '../components/ProjectForm';
import StatusMessage from '../components/StatusMessage';

export default function ProjectEditPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const isEditing = Boolean(id);

  const [project, setProject] = useState(null);
  const [loading, setLoading] = useState(isEditing);
  const [error, setError] = useState('');

  useEffect(() => {
    if (!isEditing) return;

    const controller = new AbortController();

    async function loadProject() {
      try {
        const data = await getProject(id, controller.signal);
        setProject(data);
      } catch (err) {
        if (err.name !== 'AbortError') {
          setError(
            err.status === 404
              ? 'Dit project bestaat niet.'
              : err.message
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
  }, [id, isEditing]);

  async function handleSubmit(formData) {
    if (isEditing) {
      await updateProject(id, formData);
    } else {
      await createProject(formData);
    }

    navigate('/projects', {
      state: {
        success: isEditing
          ? 'Project bijgewerkt.'
          : 'Project opgeslagen.',
      },
    });
  }

  if (loading) {
    return <StatusMessage type="loading" message="Project laden..." />;
  }

  if (error) {
    return (
      <section>
        <StatusMessage type="error" message={error} />
        <Link to="/projects">Terug naar projecten</Link>
      </section>
    );
  }

  return (
    <section className="form-page">
      <Link to="/projects">← Terug naar projecten</Link>

      <h1>{isEditing ? 'Project bewerken' : 'Nieuw project aanmaken'}</h1>

      <ProjectForm
        initialData={project}
        onSubmit={handleSubmit}
        submitLabel={isEditing ? 'Wijzigingen opslaan' : 'Project aanmaken'}
      />
    </section>
  );
}
