"use client";

import Link from "next/link";
import { useAuth } from "@/context/AuthContext";
import { Button } from "@/components/ui/Button";

export function NavHeader() {
  const { logout } = useAuth();

  return (
    <header className="flex items-center justify-between border-b bg-white px-6 py-4">
      <nav className="flex gap-4 text-sm font-medium text-gray-700">
        <Link href="/dashboard" className="hover:text-blue-600">
          Dashboard
        </Link>
        <Link href="/tasks" className="hover:text-blue-600">
          Tasks
        </Link>
        <Link href="/tasks/new" className="hover:text-blue-600">
          New task
        </Link>
      </nav>
      <Button variant="secondary" onClick={() => logout()}>
        Log out
      </Button>
    </header>
  );
}
