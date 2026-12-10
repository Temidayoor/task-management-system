import axios, { AxiosError, InternalAxiosRequestConfig } from "axios";
import { AuthResponse } from "@/types/auth";

const baseURL = process.env.NEXT_PUBLIC_API_BASE_URL ?? "https://localhost:7011/api";

export const apiClient = axios.create({ baseURL });

let accessToken: string | null = null;
let refreshToken: string | null = null;

export function setTokens(tokens: { accessToken: string; refreshToken: string } | null) {
  accessToken = tokens?.accessToken ?? null;
  refreshToken = tokens?.refreshToken ?? null;

  if (typeof window !== "undefined") {
    if (tokens) {
      window.localStorage.setItem("refreshToken", tokens.refreshToken);
    } else {
      window.localStorage.removeItem("refreshToken");
    }
  }
}

export function loadStoredRefreshToken(): string | null {
  if (typeof window === "undefined") {
    return null;
  }
  return window.localStorage.getItem("refreshToken");
}

let onUnauthorized: (() => void) | null = null;
export function setUnauthorizedHandler(handler: () => void) {
  onUnauthorized = handler;
}

apiClient.interceptors.request.use((config) => {
  if (accessToken) {
    config.headers.Authorization = `Bearer ${accessToken}`;
  }
  return config;
});

let isRefreshing = false;
let pendingRequests: Array<(token: string | null) => void> = [];

function subscribeTokenRefresh(callback: (token: string | null) => void) {
  pendingRequests.push(callback);
}

function onRefreshed(token: string | null) {
  pendingRequests.forEach((callback) => callback(token));
  pendingRequests = [];
}

apiClient.interceptors.response.use(
  (response) => response,
  async (error: AxiosError) => {
    const originalRequest = error.config as (InternalAxiosRequestConfig & { _retry?: boolean }) | undefined;

    if (error.response?.status !== 401 || !originalRequest || originalRequest._retry) {
      return Promise.reject(error);
    }

    if (originalRequest.url?.includes("/auth/")) {
      return Promise.reject(error);
    }

    if (isRefreshing) {
      return new Promise((resolve, reject) => {
        subscribeTokenRefresh((token) => {
          if (!token) {
            reject(error);
            return;
          }
          originalRequest._retry = true;
          originalRequest.headers.Authorization = `Bearer ${token}`;
          resolve(apiClient(originalRequest));
        });
      });
    }

    isRefreshing = true;

    try {
      const storedRefreshToken = refreshToken ?? loadStoredRefreshToken();
      if (!storedRefreshToken) {
        throw new Error("No refresh token available.");
      }

      const { data } = await axios.post<AuthResponse>(`${baseURL}/auth/refresh`, {
        refreshToken: storedRefreshToken
      });

      setTokens({ accessToken: data.accessToken, refreshToken: data.refreshToken });
      onRefreshed(data.accessToken);

      originalRequest._retry = true;
      originalRequest.headers.Authorization = `Bearer ${data.accessToken}`;
      return apiClient(originalRequest);
    } catch (refreshError) {
      onRefreshed(null);
      setTokens(null);
      onUnauthorized?.();
      return Promise.reject(refreshError);
    } finally {
      isRefreshing = false;
    }
  }
);
