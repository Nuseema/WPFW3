
import { Navigate, Route, Routes } from 'react-router-dom';

import Layout from './components/Layout';

import ProjectsPage from './pages/ProjectsPage';
import ProjectDetailPage from './pages/ProjectDetailPage';
import ProjectEditPage from './pages/ProjectEditPage';

import BlogPostsPage from './pages/BlogPostsPage';
import BlogPostDetailPage from './pages/BlogPostDetailPage';
import BlogPostEditPage from './pages/BlogPostEditPage';

import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import NotFoundPage from './pages/NotFoundPage';

function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route
          path="/"
          element={<Navigate to="/projects" replace />}
        />

        <Route
          path="/projects"
          element={<ProjectsPage />}
        />
        <Route
          path="/projects/new"
          element={<ProjectEditPage />}
        />
        <Route
          path="/projects/:id"
          element={<ProjectDetailPage />}
        />
        <Route
          path="/projects/:id/edit"
          element={<ProjectEditPage />}
        />

        <Route
          path="/blogposts"
          element={<BlogPostsPage />}
        />
        <Route
          path="/blogposts/new"
          element={<BlogPostEditPage />}
        />
        <Route
          path="/blogposts/:id"
          element={<BlogPostDetailPage />}
        />
        <Route
          path="/blogposts/:id/edit"
          element={<BlogPostEditPage />}
        />

        <Route
          path="/login"
          element={<LoginPage />}
        />
        <Route
          path="/register"
          element={<RegisterPage />}
        />

        <Route
          path="*"
          element={<NotFoundPage />}
        />
      </Route>
    </Routes>
  );
}

export default App;
