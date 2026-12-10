"use client";

import { FormEvent, useState } from "react";
import { Button } from "@/components/ui/Button";
import { Input } from "@/components/ui/Input";
import { ErrorMessage } from "@/components/feedback/ErrorMessage";
import { utcIsoToLocalInputValue, localInputValueToUtcIso } from "@/hooks/useLocalDateTime";
import { TaskItemStatus, TaskPriority, TaskResponse } from "@/types/task";

export interface TaskFormValues {
  title: string;
  description: string;
  dueDateUtc: string;
  priority: TaskPriority;
  status: TaskItemStatus;
}

interface TaskFormProps {
  initialTask?: TaskResponse;
  submitLabel: string;
  isSubmitting: boolean;
  error: string | null;
  onSubmit: (values: TaskFormValues) => void;
}

export function TaskForm({ initialTask, submitLabel, isSubmitting, error, onSubmit }: TaskFormProps) {
  const [title, setTitle] = useState(initialTask?.title ?? "");
  const [description, setDescription] = useState(initialTask?.description ?? "");
  const [dueDateLocal, setDueDateLocal] = useState(
    initialTask ? utcIsoToLocalInputValue(initialTask.dueDateUtc) : ""
  );
  const [priority, setPriority] = useState<TaskPriority>(initialTask?.priority ?? "Medium");
  const [status, setStatus] = useState<TaskItemStatus>(initialTask?.status ?? "Pending");
  const [validationError, setValidationError] = useState<string | null>(null);

  function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setValidationError(null);

    if (title.trim().length === 0) {
      setValidationError("Title is required.");
      return;
    }

    if (!dueDateLocal) {
      setValidationError("Due date is required.");
      return;
    }

    onSubmit({
      title,
      description,
      dueDateUtc: localInputValueToUtcIso(dueDateLocal),
      priority,
      status
    });
  }

  return (
    <form onSubmit={handleSubmit} className="space-y-4">
      {(error ?? validationError) && <ErrorMessage message={error ?? validationError ?? ""} />}

      <div>
        <label className="mb-1 block text-sm font-medium text-gray-700">Title</label>
        <Input value={title} onChange={(e) => setTitle(e.target.value)} maxLength={200} required />
      </div>

      <div>
        <label className="mb-1 block text-sm font-medium text-gray-700">Description</label>
        <textarea
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          maxLength={2000}
          rows={4}
          className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
        />
      </div>

      <div className="grid grid-cols-2 gap-4">
        <div>
          <label className="mb-1 block text-sm font-medium text-gray-700">Due date</label>
          <Input
            type="datetime-local"
            value={dueDateLocal}
            onChange={(e) => setDueDateLocal(e.target.value)}
            required
          />
        </div>
        <div>
          <label className="mb-1 block text-sm font-medium text-gray-700">Priority</label>
          <select
            value={priority}
            onChange={(e) => setPriority(e.target.value as TaskPriority)}
            className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
          >
            <option value="Low">Low</option>
            <option value="Medium">Medium</option>
            <option value="High">High</option>
          </select>
        </div>
      </div>

      {initialTask && (
        <div>
          <label className="mb-1 block text-sm font-medium text-gray-700">Status</label>
          <select
            value={status}
            onChange={(e) => setStatus(e.target.value as TaskItemStatus)}
            className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
          >
            <option value="Pending">Pending</option>
            <option value="InProgress">In Progress</option>
            <option value="Completed">Completed</option>
          </select>
        </div>
      )}

      <Button type="submit" disabled={isSubmitting}>
        {isSubmitting ? "Saving..." : submitLabel}
      </Button>
    </form>
  );
}
