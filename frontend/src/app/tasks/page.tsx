"use client";

import { useEffect, useState } from "react";
import { deleteTask, getTasks } from "@/api/tasks";
import { ProtectedLayout } from "@/layouts/ProtectedLayout";
import { NavHeader } from "@/layouts/NavHeader";
import { TaskFilters } from "@/components/tasks/TaskFilters";
import { TaskTable } from "@/components/tasks/TaskTable";
import { Pagination } from "@/components/tasks/Pagination";
import { LoadingSpinner } from "@/components/feedback/LoadingSpinner";
import { ErrorMessage } from "@/components/feedback/ErrorMessage";
import { PagedResult, TaskListQuery, TaskResponse } from "@/types/task";

const defaultQuery: TaskListQuery = { page: 1, pageSize: 10 };

export default function TasksPage() {
  const [query, setQuery] = useState<TaskListQuery>(defaultQuery);
  const [result, setResult] = useState<PagedResult<TaskResponse> | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  function loadTasks() {
    setIsLoading(true);
    setError(null);
    getTasks(query)
      .then(setResult)
      .catch(() => setError("Failed to load tasks."))
      .finally(() => setIsLoading(false));
  }

  useEffect(loadTasks, [query]);

  async function handleDelete(task: TaskResponse) {
    if (!window.confirm(`Delete "${task.title}"?`)) {
      return;
    }
    try {
      await deleteTask(task.id);
      loadTasks();
    } catch {
      setError("Failed to delete task.");
    }
  }

  return (
    <ProtectedLayout>
      <NavHeader />
      <main className="mx-auto w-full max-w-5xl flex-1 space-y-6 p-6">
        <h1 className="text-xl font-semibold text-gray-900">Tasks</h1>
        <TaskFilters query={query} onChange={setQuery} />
        {error && <ErrorMessage message={error} />}
        {isLoading ? (
          <LoadingSpinner />
        ) : (
          result && (
            <>
              <TaskTable tasks={result.items} onDelete={handleDelete} />
              <Pagination
                page={result.page}
                totalPages={result.totalPages}
                onPageChange={(page) => setQuery({ ...query, page })}
              />
            </>
          )
        )}
      </main>
    </ProtectedLayout>
  );
}
