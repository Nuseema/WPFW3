
import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import {
  createBlogPost,
  getBlogPost,
  updateBlogPost,
} from '../api/blogPostsApi';
import BlogPostForm from '../components/BlogPostForm';
import StatusMessage from '../components/StatusMessage';

export default function BlogPostEditPage() {
  const { id } = useParams();
  const navigate = useNavigate();
  const isEditing = Boolean(id);

  const [blogPost, setBlogPost] = useState(null);
  const [loading, setLoading] = useState(isEditing);
  const [error, setError] = useState('');

  useEffect(() => {
    if (!isEditing) return;

    const controller = new AbortController();

    async function loadBlogPost() {
      try {
        const data = await getBlogPost(id, controller.signal);
        setBlogPost(data);
      } catch (err) {
        if (err.name !== 'AbortError') {
          setError(
            err.status === 404
              ? 'Deze blogpost bestaat niet.'
              : err.message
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
  }, [id, isEditing]);

  async function handleSubmit(formData) {
    if (isEditing) {
      await updateBlogPost(id, formData);
    } else {
      await createBlogPost(formData);
    }

    navigate('/blogposts', {
      state: {
        success: isEditing
          ? 'Blogpost bijgewerkt.'
          : 'Blogpost opgeslagen.',
      },
    });
  }

  if (loading) {
    return <StatusMessage type="loading" message="Blogpost laden..." />;
  }

  if (error) {
    return (
      <section>
        <StatusMessage type="error" message={error} />
        <Link to="/blogposts">Terug naar blogposts</Link>
      </section>
    );
  }

  return (
    <section className="form-page">
      <Link to="/blogposts">← Terug naar blogposts</Link>

      <h1>{isEditing ? 'Blogpost bewerken' : 'Nieuwe blogpost aanmaken'}</h1>

      <BlogPostForm
        initialData={blogPost}
        onSubmit={handleSubmit}
        submitLabel={isEditing ? 'Wijzigingen opslaan' : 'Blogpost aanmaken'}
      />
    </section>
  );
}
