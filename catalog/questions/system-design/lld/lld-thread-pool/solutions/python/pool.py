from models import Task, Worker
from policies import FifoPolicy, PriorityPolicy
from queueing import TaskQueue


class Pool:
    """Owns the workers, the shared queue and the tasks, and settles whatever has ended up to a given time."""

    def __init__(self, count):
        self.workers = [Worker(f"W-{i}") for i in range(1, max(1, count) + 1)]
        self.queue = TaskQueue()
        self.tasks = {}
        self.finished = []
        self.failed = []
        self.fifo_policy = FifoPolicy()
        self.priority_policy = PriorityPolicy()
        self.policy = self.fifo_policy
        self.stopped = False

    def submit(self, name, cost, priority, fails, at):
        self.advance(at)
        if self.stopped or not name or cost < 1:
            return None
        task = Task(f"T-{len(self.tasks) + 1}", name, cost, priority, fails)
        self.tasks[task.id] = task
        self.queue.add(task)
        self._dispatch(at)
        return task

    def advance(self, now):
        """Ends tasks one at a time, earliest end first and lowest worker first, and refills each worker as it frees."""
        while True:
            nxt = None
            for worker in self.workers:
                current = worker.current
                if current is not None and current.finish_at <= now and (
                        nxt is None or current.finish_at < nxt.current.finish_at):
                    nxt = worker
            if nxt is None:
                return
            task = nxt.current
            nxt.current = None
            task.status = "failed" if task.fails else "done"
            self.finished.append(task.id)
            if task.fails:
                self.failed.append(task.id)
            self._dispatch(task.finish_at)

    def _dispatch(self, at):
        for worker in self.workers:
            if worker.current is not None:
                continue
            task = self.queue.take(self.policy)
            if task is None:
                return
            task.status = "running"
            task.worker = worker.name
            task.finish_at = at + task.cost
            worker.current = task

    def status_of(self, task_id):
        task = self.tasks.get(task_id)
        return "" if task is None else task.status

    def worker_of(self, task_id):
        task = self.tasks.get(task_id)
        return "" if task is None else task.worker

    def finished_ids(self):
        return list(self.finished)

    def failed_ids(self):
        return list(self.failed)

    def idle_count(self):
        return sum(1 for worker in self.workers if worker.current is None)

    def queue_size(self):
        return self.queue.size()

    def shutdown(self, at):
        self.advance(at)
        if self.stopped:
            return False
        self.stopped = True
        return True

    def shutdown_now(self, at):
        self.advance(at)
        self.stopped = True
        dropped = self.queue.drain()
        for task in dropped:
            task.status = "dropped"
        return len(dropped)

    def terminated(self):
        return self.stopped and self.queue.size() == 0 and self.idle_count() == len(self.workers)

    def set_policy(self, name):
        if name == "fifo":
            self.policy = self.fifo_policy
            return True
        if name == "priority":
            self.policy = self.priority_policy
            return True
        return False
