import { apiClient } from "@/api/client";
import {
  CreateTaskRequest,
  PagedResult,
  TaskListQuery,
  TaskResponse,
  TaskSummaryResponse,
  UpdateTaskRequest
} from "@/types/task";

export async function getTasks(query: TaskListQuery): Promise<PagedResult<TaskResponse>> {
  const { data } = await apiClient.get<PagedResult<TaskResponse>>("/tasks", { params: query });
  return data;
}

export async function getTaskSummary(): Promise<TaskSummaryResponse> {
  const { data } = await apiClient.get<TaskSummaryResponse>("/tasks/summary");
  return data;
}

export async function getTask(id: string): Promise<TaskResponse> {
  const { data } = await apiClient.get<TaskResponse>(`/tasks/${id}`);
  return data;
}

export async function createTask(request: CreateTaskRequest): Promise<TaskResponse> {
  const { data } = await apiClient.post<TaskResponse>("/tasks", request);
  return data;
}

export async function updateTask(id: string, request: UpdateTaskRequest): Promise<TaskResponse> {
  const { data } = await apiClient.put<TaskResponse>(`/tasks/${id}`, request);
  return data;
}

export async function deleteTask(id: string): Promise<void> {
  await apiClient.delete(`/tasks/${id}`);
}
