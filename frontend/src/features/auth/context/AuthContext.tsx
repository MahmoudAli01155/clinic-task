import { createContext, useCallback, useEffect, useMemo, useState, type ReactNode } from 'react';
import { setUnauthorizedHandler } from '../../../shared/api/httpClient';
import { sessionStorageService } from '../../../shared/lib/sessionStorage';
import * as authApi from '../api/authApi';
import type { LoginRequest, Session } from '../types';

interface AuthContextValue {
  session: Session | null;
  signIn: (request: LoginRequest) => Promise<void>;
  signOut: () => void;
}

export const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(() => sessionStorageService.load());

  const signIn = useCallback(async (request: LoginRequest) => {
    const newSession = await authApi.login(request);
    sessionStorageService.save(newSession);
    setSession(newSession);
  }, []);

  const signOut = useCallback(() => {
    sessionStorageService.clear();
    setSession(null);
  }, []);

  useEffect(() => {
    setUnauthorizedHandler(signOut);
    return () => setUnauthorizedHandler(null);
  }, [signOut]);

  const value = useMemo(() => ({ session, signIn, signOut }), [session, signIn, signOut]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
