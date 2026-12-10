export type TaskPriority = "Low" | "Medium" | "High";
export type TaskItemStatus = "Pending" | "InProgress" | "Completed";

export interface TaskResponse {
  id: string;
  title: string;
  description: string | null;
  dueDateUtc: string;
  priority: TaskPriority;
  status: TaskItemStatus;
  isOverdue: boolean;
  rowVersion: string;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface CreateTaskRequest {
  title: string;
  description: string | null;
  dueDateUtc: string;
  priority: TaskPriority;
}

export interface UpdateTaskRequest {
  title: string;
  description: string | null;
  dueDateUtc: string;
  priority: TaskPriority;
  status: TaskItemStatus;
  rowVersion: string;
}

export interface TaskListQuery {
  search?: string;
  status?: TaskItemStatus;
  priority?: TaskPriority;
  sortBy?: "dueDate" | "priority" | "createdAt";
  sortOrder?: "asc" | "desc";
  page: number;
  pageSize: number;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface TaskSummaryResponse {
  total: number;
  pending: number;
  inProgress: number;
  completed: number;
  overdue: number;
}
