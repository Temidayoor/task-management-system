import Link from "next/link";
import { Button } from "@/components/ui/Button";
import { EmptyState } from "@/components/feedback/EmptyState";
import { TaskResponse } from "@/types/task";

interface TaskTableProps {
  tasks: TaskResponse[];
  onDelete: (task: TaskResponse) => void;
}

const priorityColor: Record<string, string> = {
  Low: "text-gray-600",
  Medium: "text-amber-600",
  High: "text-red-600"
};

export function TaskTable({ tasks, onDelete }: TaskTableProps) {
  if (tasks.length === 0) {
    return <EmptyState message="No tasks found. Try adjusting your filters or create a new task." />;
  }

  return (
    <table className="w-full border-collapse text-left text-sm">
      <thead>
        <tr className="border-b text-gray-500">
          <th className="py-2">Title</th>
          <th className="py-2">Due date</th>
          <th className="py-2">Priority</th>
          <th className="py-2">Status</th>
          <th className="py-2">Actions</th>
        </tr>
      </thead>
      <tbody>
        {tasks.map((task) => (
          <tr key={task.id} className="border-b last:border-0">
            <td className="py-2">
              <Link href={`/tasks/${task.id}`} className="text-blue-600 hover:underline">
                {task.title}
              </Link>
              {task.isOverdue && (
                <span className="ml-2 rounded bg-red-100 px-2 py-0.5 text-xs text-red-700">Overdue</span>
              )}
            </td>
            <td className="py-2">{new Date(task.dueDateUtc).toLocaleString()}</td>
            <td className={`py-2 font-medium ${priorityColor[task.priority]}`}>{task.priority}</td>
            <td className="py-2">{task.status}</td>
            <td className="py-2">
              <div className="flex gap-2">
                <Link href={`/tasks/${task.id}`} className="text-sm text-blue-600 hover:underline">
                  Edit
                </Link>
                <Button variant="danger" className="px-2 py-1 text-xs" onClick={() => onDelete(task)}>
                  Delete
                </Button>
              </div>
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
