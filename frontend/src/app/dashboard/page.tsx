"use client";

import { useEffect, useState } from "react";
import { getTaskSummary } from "@/api/tasks";
import { ProtectedLayout } from "@/layouts/ProtectedLayout";
import { NavHeader } from "@/layouts/NavHeader";
import { SummaryCards } from "@/components/dashboard/SummaryCards";
import { LoadingSpinner } from "@/components/feedback/LoadingSpinner";
import { ErrorMessage } from "@/components/feedback/ErrorMessage";
import { TaskSummaryResponse } from "@/types/task";

export default function DashboardPage() {
  const [summary, setSummary] = useState<TaskSummaryResponse | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    getTaskSummary()
      .then(setSummary)
      .catch(() => setError("Failed to load dashboard summary."))
      .finally(() => setIsLoading(false));
  }, []);

  return (
    <ProtectedLayout>
      <NavHeader />
      <main className="mx-auto w-full max-w-5xl flex-1 p-6">
        <h1 className="mb-6 text-xl font-semibold text-gray-900">Dashboard</h1>
        {isLoading && <LoadingSpinner />}
        {error && <ErrorMessage message={error} />}
        {summary && <SummaryCards summary={summary} />}
      </main>
    </ProtectedLayout>
  );
}
