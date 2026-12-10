"use client";

import { createContext, useCallback, useContext, useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import * as authApi from "@/api/auth";
import { apiClient, loadStoredRefreshToken, setTokens, setUnauthorizedHandler } from "@/api/client";
import { LoginRequest, RegisterRequest } from "@/types/auth";

interface AuthContextValue {
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (request: LoginRequest) => Promise<void>;
  register: (request: RegisterRequest) => Promise<void>;
  logout: () => Promise<void>;
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [isAuthenticated, setIsAuthenticated] = useState(false);
  const [isLoading, setIsLoading] = useState(true);
  const [currentRefreshToken, setCurrentRefreshToken] = useState<string | null>(null);
  const router = useRouter();

  const clearSession = useCallback(() => {
    setTokens(null);
    setCurrentRefreshToken(null);
    setIsAuthenticated(false);
  }, []);

  useEffect(() => {
    setUnauthorizedHandler(() => {
      clearSession();
      router.push("/login");
    });
  }, [clearSession, router]);

  useEffect(() => {
    const storedRefreshToken = loadStoredRefreshToken();
    if (!storedRefreshToken) {
      setIsLoading(false);
      return;
    }

    apiClient
      .post("/auth/refresh", { refreshToken: storedRefreshToken })
      .then(({ data }) => {
        setTokens({ accessToken: data.accessToken, refreshToken: data.refreshToken });
        setCurrentRefreshToken(data.refreshToken);
        setIsAuthenticated(true);
      })
      .catch(() => {
        clearSession();
      })
      .finally(() => setIsLoading(false));
  }, [clearSession]);

  const login = useCallback(async (request: LoginRequest) => {
    const response = await authApi.login(request);
    setTokens(response);
    setCurrentRefreshToken(response.refreshToken);
    setIsAuthenticated(true);
  }, []);

  const register = useCallback(async (request: RegisterRequest) => {
    const response = await authApi.register(request);
    setTokens(response);
    setCurrentRefreshToken(response.refreshToken);
    setIsAuthenticated(true);
  }, []);

  const logout = useCallback(async () => {
    if (currentRefreshToken) {
      await authApi.logout(currentRefreshToken).catch(() => undefined);
    }
    clearSession();
    router.push("/login");
  }, [currentRefreshToken, clearSession, router]);

  return (
    <AuthContext.Provider value={{ isAuthenticated, isLoading, login, register, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth must be used within an AuthProvider.");
  }
  return context;
}
