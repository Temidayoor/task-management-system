"use client";

import { useEffect, useState } from "react";
import { Input } from "@/components/ui/Input";
import { useDebouncedValue } from "@/hooks/useDebouncedValue";
import { TaskListQuery } from "@/types/task";

interface TaskFiltersProps {
  query: TaskListQuery;
  onChange: (query: TaskListQuery) => void;
}

export function TaskFilters({ query, onChange }: TaskFiltersProps) {
  const [searchInput, setSearchInput] = useState(query.search ?? "");
  const debouncedSearch = useDebouncedValue(searchInput, 400);

  useEffect(() => {
    onChange({ ...query, search: debouncedSearch || undefined, page: 1 });
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [debouncedSearch]);

  return (
    <div className="flex flex-wrap items-end gap-4">
      <div className="min-w-[200px] flex-1">
        <label className="mb-1 block text-sm font-medium text-gray-700">Search</label>
        <Input
          value={searchInput}
          onChange={(e) => setSearchInput(e.target.value)}
          placeholder="Search by title..."
        />
      </div>

      <div>
        <label className="mb-1 block text-sm font-medium text-gray-700">Status</label>
        <select
          value={query.status ?? ""}
          onChange={(e) =>
            onChange({ ...query, status: (e.target.value || undefined) as TaskListQuery["status"], page: 1 })
          }
          className="rounded-md border border-gray-300 px-3 py-2 text-sm"
        >
          <option value="">All</option>
          <option value="Pending">Pending</option>
          <option value="InProgress">In Progress</option>
          <option value="Completed">Completed</option>
        </select>
      </div>

      <div>
        <label className="mb-1 block text-sm font-medium text-gray-700">Priority</label>
        <select
          value={query.priority ?? ""}
          onChange={(e) =>
            onChange({ ...query, priority: (e.target.value || undefined) as TaskListQuery["priority"], page: 1 })
          }
          className="rounded-md border border-gray-300 px-3 py-2 text-sm"
        >
          <option value="">All</option>
          <option value="Low">Low</option>
          <option value="Medium">Medium</option>
          <option value="High">High</option>
        </select>
      </div>

      <div>
        <label className="mb-1 block text-sm font-medium text-gray-700">Sort by</label>
        <select
          value={query.sortBy ?? "createdAt"}
          onChange={(e) => onChange({ ...query, sortBy: e.target.value as TaskListQuery["sortBy"] })}
          className="rounded-md border border-gray-300 px-3 py-2 text-sm"
        >
          <option value="createdAt">Created</option>
          <option value="dueDate">Due date</option>
          <option value="priority">Priority</option>
        </select>
      </div>

      <div>
        <label className="mb-1 block text-sm font-medium text-gray-700">Order</label>
        <select
          value={query.sortOrder ?? "asc"}
          onChange={(e) => onChange({ ...query, sortOrder: e.target.value as TaskListQuery["sortOrder"] })}
          className="rounded-md border border-gray-300 px-3 py-2 text-sm"
        >
          <option value="asc">Ascending</option>
          <option value="desc">Descending</option>
        </select>
      </div>
    </div>
  );
}
