import { zodResolver } from '@hookform/resolvers/zod';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { ApiError } from '../../../shared/api/ApiError';
import { useAuth } from '../hooks/useAuth';
import { loginSchema, type LoginFormValues } from '../schemas/loginSchema';

interface LoginFormProps {
  onSuccess: () => void;
}

export function LoginForm({ onSuccess }: LoginFormProps) {
  const { signIn } = useAuth();
  const [serverError, setServerError] = useState<string | null>(null);

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<LoginFormValues>({ resolver: zodResolver(loginSchema) });

  const submit = handleSubmit(async (values) => {
    setServerError(null);

    try {
      await signIn(values);
      onSuccess();
    } catch (error) {
      setServerError(error instanceof ApiError ? error.message : 'Unable to reach the server.');
    }
  });

  return (
    <form className="login-form" onSubmit={submit} noValidate>
      {serverError && <div className="alert alert--error">{serverError}</div>}

      <div className={`field ${errors.username ? 'field--invalid' : ''}`}>
        <label htmlFor="username">Username</label>
        <input id="username" autoComplete="username" {...register('username')} />
        {errors.username && <span className="field__error">{errors.username.message}</span>}
      </div>

      <div className={`field ${errors.password ? 'field--invalid' : ''}`}>
        <label htmlFor="password">Password</label>
        <input id="password" type="password" autoComplete="current-password" {...register('password')} />
        {errors.password && <span className="field__error">{errors.password.message}</span>}
      </div>

      <button className="button" type="submit" disabled={isSubmitting}>
        {isSubmitting ? 'Signing in...' : 'Sign in'}
      </button>
    </form>
  );
}
