from dataclasses import dataclass


@dataclass(eq=False)
class Task:
    """One submitted task: what it costs, how it ends, and where it is now."""
    id: str
    name: str
    cost: int
    priority: int
    fails: bool
    status: str = "queued"
    worker: str = ""
    finish_at: int = 0


@dataclass(eq=False)
class Worker:
    """One worker, with the task it is running now, if any."""
    name: str
    current: object = None
