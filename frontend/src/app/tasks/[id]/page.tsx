"use client";

import { useEffect, useState } from "react";
import { useParams, useRouter } from "next/navigation";
import { AxiosError } from "axios";
import { deleteTask, getTask, updateTask } from "@/api/tasks";
import { ProtectedLayout } from "@/layouts/ProtectedLayout";
import { NavHeader } from "@/layouts/NavHeader";
import { TaskForm, TaskFormValues } from "@/components/forms/TaskForm";
import { LoadingSpinner } from "@/components/feedback/LoadingSpinner";
import { ErrorMessage } from "@/components/feedback/ErrorMessage";
import { Button } from "@/components/ui/Button";
import { TaskResponse } from "@/types/task";

export default function TaskDetailPage() {
  const { id } = useParams<{ id: string }>();
  const router = useRouter();

  const [task, setTask] = useState<TaskResponse | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [isConflict, setIsConflict] = useState(false);

  function loadTask() {
    setIsLoading(true);
    getTask(id)
      .then(setTask)
      .catch(() => setLoadError("Task not found."))
      .finally(() => setIsLoading(false));
  }

  useEffect(loadTask, [id]);

  async function handleSubmit(values: TaskFormValues) {
    if (!task) {
      return;
    }

    setIsSubmitting(true);
    setSubmitError(null);
    setIsConflict(false);

    try {
      const updated = await updateTask(task.id, {
        title: values.title,
        description: values.description || null,
        dueDateUtc: values.dueDateUtc,
        priority: values.priority,
        status: values.status,
        rowVersion: task.rowVersion
      });
      setTask(updated);
      router.push("/tasks");
    } catch (err) {
      const axiosError = err as AxiosError<{ title?: string; errors?: Record<string, string[]> }>;
      if (axiosError.response?.status === 409) {
        setIsConflict(true);
        setSubmitError("This task was changed elsewhere. Reload to see the latest version before saving again.");
      } else {
        const firstFieldError = Object.values(axiosError.response?.data?.errors ?? {})[0]?.[0];
        setSubmitError(firstFieldError ?? axiosError.response?.data?.title ?? "Failed to update task.");
      }
    } finally {
      setIsSubmitting(false);
    }
  }

  async function handleDelete() {
    if (!task || !window.confirm(`Delete "${task.title}"?`)) {
      return;
    }
    await deleteTask(task.id);
    router.push("/tasks");
  }

  return (
    <ProtectedLayout>
      <NavHeader />
      <main className="mx-auto w-full max-w-lg flex-1 p-6">
        <h1 className="mb-6 text-xl font-semibold text-gray-900">Edit task</h1>
        {isLoading && <LoadingSpinner />}
        {loadError && <ErrorMessage message={loadError} />}
        {task && (
          <>
            <TaskForm
              initialTask={task}
              submitLabel="Save changes"
              isSubmitting={isSubmitting}
              error={submitError}
              onSubmit={handleSubmit}
            />
            {isConflict && (
              <Button variant="secondary" className="mt-3" onClick={loadTask}>
                Reload latest version
              </Button>
            )}
            <Button variant="danger" className="mt-6" onClick={handleDelete}>
              Delete task
            </Button>
          </>
        )}
      </main>
    </ProtectedLayout>
  );
}
