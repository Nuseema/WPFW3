
import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';

import { getBlogPost, deleteBlogPost } from '../api/blogPostsApi';
import StatusMessage from '../components/StatusMessage';
import ConfirmDelete from '../components/ConfirmDelete';
import { useAuth } from '../context/AuthContext';

export default function BlogPostDetailPage() {
  const { id } = useParams();
  const navigate = useNavigate();

  const [blogPost, setBlogPost] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [showDeleteConfirmation, setShowDeleteConfirmation] = useState(false);
  const [deleting, setDeleting] = useState(false);

  const { hasRole } = useAuth();
  const canEdit = hasRole('Editor') || hasRole('Admin');

  useEffect(() => {
    const controller = new AbortController();

    async function loadBlogPost() {
      setLoading(true);
      setBlogPost(null);
      setError('');

      try {
        const data = await getBlogPost(id, controller.signal);
        setBlogPost(data);
      } catch (err) {
        if (err.name !== 'AbortError') {
          setError(
            err.status === 404
              ? 'Deze blogpost bestaat niet.'
              : err.message || 'Blogpost kon niet worden geladen.'
          );
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadBlogPost();

    return () => controller.abort();
  }, [id]);

  async function handleDelete() {
    setDeleting(true);
    setError('');

    try {
      await deleteBlogPost(id);

      navigate('/blogposts', {
        state: {
          success: 'Blogpost verwijderd.',
        },
      });
    } catch (err) {
      setError(err.message || 'Blogpost verwijderen is mislukt.');
      setDeleting(false);
      setShowDeleteConfirmation(false);
    }
  }

  if (loading) {
    return <StatusMessage type="loading" message="Bezig met laden..." />;
  }

  if (error && !blogPost) {
    return (
      <section>
        <StatusMessage type="error" message={error} />
        <Link to="/blogposts">Terug naar blogposts</Link>
      </section>
    );
  }

  if (!blogPost) {
    return <StatusMessage type="error" message="Blogpost niet gevonden." />;
  }

  return (
    <article className="detail-page">
      <Link to="/blogposts">← Terug naar blogposts</Link>

      <h1>{blogPost.titel}</h1>

      {blogPost.publicatiedatum && (
        <p>
          Gepubliceerd op:{' '}
          {new Date(blogPost.publicatiedatum).toLocaleDateString('nl-NL')}
        </p>
      )}

      <div className="detail-description">
        {blogPost.inhoud}
      </div>

      {error && (
        <StatusMessage type="error" message={error} />
      )}

      {canEdit && (
        <div className="button-group">
          <Link
            className="primary-link"
            to={`/blogposts/${blogPost.id}/edit`}
          >
            Blogpost bewerken
          </Link>

          <button
            type="button"
            className="button-danger"
            onClick={() => setShowDeleteConfirmation(true)}
            disabled={deleting}
          >
            Blogpost verwijderen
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
          message="Blogpost wordt verwijderd..."
        />
      )}
    </article>
  );
}
