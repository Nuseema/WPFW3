
import { Link } from 'react-router-dom';

export default function ProjectCard({ project }) {
  return (
    <article className="content-card">
      <h2>{project.titel}</h2>

      <p>{project.beschrijving}</p>

      {project.categorie && (
        <p className="category">{project.categorie}</p>
      )}

      <Link to={`/projects/${project.id}`}>
        Bekijk project →
      </Link>
    </article>
  );
}
