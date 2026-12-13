
import { useEffect, useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { getBlogPosts } from '../api/blogPostsApi';
import BlogPostCard from '../components/BlogPostCard';
import StatusMessage from '../components/StatusMessage';
import { useAuth } from '../context/AuthContext';

export default function BlogPostsPage() {
  const [blogPosts, setBlogPosts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const { hasRole } = useAuth();
  const location = useLocation();
  const navigate = useNavigate();

  const [successMessage] = useState(location.state?.success || '');
  const canEdit = hasRole('Editor') || hasRole('Admin');

  useEffect(() => {
    const controller = new AbortController();

    async function loadBlogPosts() {
      setLoading(true);
      setError('');

      try {
        const data = await getBlogPosts(controller.signal);
        setBlogPosts(data || []);
      } catch (err) {
        if (err.name !== 'AbortError') {
          setError(err.message || 'Blogposts konden niet worden geladen.');
        }
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadBlogPosts();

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
          <h1>Mijn blogposts</h1>
          <p>Lees mijn artikelen en berichten.</p>
        </div>

        {canEdit && (
          <Link className="primary-link" to="/blogposts/new">
            Nieuwe blogpost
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

      {!loading && !error && blogPosts.length === 0 && (
        <StatusMessage
          type="empty"
          message="Er zijn nog geen blogposts."
        />
      )}

      {!loading && !error && blogPosts.length > 0 && (
        <div className="card-grid">
          {blogPosts.map((blogPost) => (
            <BlogPostCard key={blogPost.id} blogPost={blogPost} />
          ))}
        </div>
      )}
    </section>
  );
}
