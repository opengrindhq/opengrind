from dataclasses import dataclass


@dataclass
class Entry:
    """One key and its value, as it sits in a bucket."""

    key: str
    value: int
