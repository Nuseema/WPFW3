
import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useState,
} from 'react';

import {
  getCurrentUser,
  login as loginRequest,
  logout as logoutRequest,
} from '../api/authApi';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);

  const refreshUser = useCallback(async (signal) => {
    try {
      const currentUser = await getCurrentUser(signal);
      setUser(currentUser);
      return currentUser;
    } catch (error) {
      if (error.name !== 'AbortError') {
        setUser(null);
      }
      return null;
    }
  }, []);

  useEffect(() => {
    const controller = new AbortController();

    async function loadUser() {
      try {
        await refreshUser(controller.signal);
      } finally {
        if (!controller.signal.aborted) {
          setLoading(false);
        }
      }
    }

    loadUser();

    return () => controller.abort();
  }, [refreshUser]);

  const login = async (email, password) => {
    await loginRequest(email, password);
    await refreshUser();
  };

  const logout = async () => {
    await logoutRequest();
    setUser(null);
  };

  const hasRole = (role) => {
    return user?.roles?.includes(role) ?? false;
  };

  const value = {
    user,
    loading,
    login,
    logout,
    refreshUser,
    hasRole,
    isAuthenticated: Boolean(user),
  };

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error('useAuth moet binnen AuthProvider worden gebruikt.');
  }

  return context;
}
