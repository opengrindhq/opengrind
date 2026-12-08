from dataclasses import dataclass


@dataclass(frozen=True)
class Selection:
    start: int
    end: int


@dataclass(frozen=True)
class Snapshot:
    cursor: int
    selection: object  # a Selection, or None


@dataclass
class Entry:
    command: object
    before: Snapshot
    after: Snapshot
