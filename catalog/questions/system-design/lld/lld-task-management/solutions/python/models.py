from dataclasses import dataclass, field


@dataclass(frozen=True)
class Change:
    """One move of a task: the old status, the new one, and who made it."""

    old: str
    next: str
    by: str

    def line(self):
        return f"{self.old}>{self.next} by {self.by}"


@dataclass
class Task:
    id: str
    title: str
    owner: str
    due: int
    status: str
    moves: list = field(default_factory=list)


@dataclass
class Project:
    id: str
    name: str
    tasks: list = field(default_factory=list)
