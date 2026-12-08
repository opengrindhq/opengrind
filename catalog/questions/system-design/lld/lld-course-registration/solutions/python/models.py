from dataclasses import dataclass, field


@dataclass(frozen=True)
class Slot:
    day: int
    start: int
    end: int

    def clashes(self, other):
        return self.day == other.day and self.start < other.end and other.start < self.end


@dataclass(eq=False)
class Course:
    code: str
    seats: int
    credits: int = 3
    slot: object = None  # a Slot, or None until one is set
    prerequisites: list = field(default_factory=list)
    roster: list = field(default_factory=list)
    waiting: list = field(default_factory=list)

    def is_full(self):
        return len(self.roster) >= self.seats

    def seats_left(self):
        return self.seats - len(self.roster)


@dataclass(eq=False)
class Student:
    name: str
    enrolled: list = field(default_factory=list)
    completed: set = field(default_factory=set)

    def credit_load(self):
        return sum(course.credits for course in self.enrolled)
