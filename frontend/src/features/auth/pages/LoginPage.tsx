import { Navigate, useNavigate } from 'react-router-dom';
import { LoginForm } from '../components/LoginForm';
import { useAuth } from '../hooks/useAuth';
import './LoginPage.css';

export function LoginPage() {
  const { session } = useAuth();
  const navigate = useNavigate();

  if (session) {
    return <Navigate to="/patients" replace />;
  }

  return (
    <main className="login-page">
      <section className="card login-page__card">
        <header className="login-page__header">
          <h1>Doctor Login</h1>
          <p>Sign in to register and manage your patients.</p>
        </header>
        <LoginForm onSuccess={() => navigate('/patients', { replace: true })} />
      </section>
    </main>
  );
}
