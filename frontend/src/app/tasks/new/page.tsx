"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { AxiosError } from "axios";
import { createTask } from "@/api/tasks";
import { ProtectedLayout } from "@/layouts/ProtectedLayout";
import { NavHeader } from "@/layouts/NavHeader";
import { TaskForm, TaskFormValues } from "@/components/forms/TaskForm";

export default function NewTaskPage() {
  const router = useRouter();
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleSubmit(values: TaskFormValues) {
    setIsSubmitting(true);
    setError(null);
    try {
      await createTask({
        title: values.title,
        description: values.description || null,
        dueDateUtc: values.dueDateUtc,
        priority: values.priority
      });
      router.push("/tasks");
    } catch (err) {
      const axiosError = err as AxiosError<{ title?: string; errors?: Record<string, string[]> }>;
      const firstFieldError = Object.values(axiosError.response?.data?.errors ?? {})[0]?.[0];
      setError(firstFieldError ?? axiosError.response?.data?.title ?? "Failed to create task.");
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <ProtectedLayout>
      <NavHeader />
      <main className="mx-auto w-full max-w-lg flex-1 p-6">
        <h1 className="mb-6 text-xl font-semibold text-gray-900">New task</h1>
        <TaskForm submitLabel="Create task" isSubmitting={isSubmitting} error={error} onSubmit={handleSubmit} />
      </main>
    </ProtectedLayout>
  );
}
