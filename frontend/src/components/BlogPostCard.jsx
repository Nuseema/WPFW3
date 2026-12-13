
import { Link } from 'react-router-dom';

export default function BlogPostCard({ blogPost }) {
  return (
    <article className="content-card">
      <h2>{blogPost.titel}</h2>

      <p>
        {blogPost.inhoud?.length > 160
          ? `${blogPost.inhoud.substring(0, 160)}...`
          : blogPost.inhoud}
      </p>

      {blogPost.publicatiedatum && (
        <p className="date">
          {new Date(blogPost.publicatiedatum).toLocaleDateString('nl-NL')}
        </p>
      )}

      <Link to={`/blogposts/${blogPost.id}`}>
        Lees blogpost →
      </Link>
    </article>
  );
}
