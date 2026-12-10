import { TaskSummaryResponse } from "@/types/task";

export function SummaryCards({ summary }: { summary: TaskSummaryResponse }) {
  const cards = [
    { label: "Total", value: summary.total, color: "bg-gray-50 text-gray-900" },
    { label: "Pending", value: summary.pending, color: "bg-yellow-50 text-yellow-800" },
    { label: "In Progress", value: summary.inProgress, color: "bg-blue-50 text-blue-800" },
    { label: "Completed", value: summary.completed, color: "bg-green-50 text-green-800" },
    { label: "Overdue", value: summary.overdue, color: "bg-red-50 text-red-800" }
  ];

  return (
    <div className="grid grid-cols-2 gap-4 sm:grid-cols-3 lg:grid-cols-5">
      {cards.map((card) => (
        <div key={card.label} className={`rounded-lg p-4 ${card.color}`}>
          <p className="text-sm font-medium">{card.label}</p>
          <p className="mt-1 text-2xl font-semibold">{card.value}</p>
        </div>
      ))}
    </div>
  );
}
