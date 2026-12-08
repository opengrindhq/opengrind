from dataclasses import dataclass
from datetime import datetime, timedelta


@dataclass(frozen=True)
class TimeRange:
    """A half-open range of local times: it contains its start and not its end, so two ranges that meet at one
    instant (09:00-09:30 and 09:30-10:00) don't overlap."""

    start: datetime
    end: datetime

    def __post_init__(self):
        if self.end <= self.start:
            raise ValueError(f"a range must end after it starts: {self.start} - {self.end}")

    @classmethod
    def of(cls, start: datetime, minutes: int) -> "TimeRange":
        return cls(start, start + timedelta(minutes=minutes))

    def overlaps(self, other: "TimeRange") -> bool:
        return self.start < other.end and other.start < self.end

    def contains(self, other: "TimeRange") -> bool:
        return other.start >= self.start and other.end <= self.end

    def length(self) -> timedelta:
        return self.end - self.start
