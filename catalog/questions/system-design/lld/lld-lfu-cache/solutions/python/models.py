from dataclasses import dataclass


@dataclass
class Entry:
    key: str
    value: int
    frequency: int = 1
