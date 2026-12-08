"""Version numbers: reading them, ordering them and showing them."""
import functools


@functools.total_ordering
class Version:
    """A version such as 1.4.2. Versions order by their numbers, the first number first."""

    __slots__ = ("numbers",)

    def __init__(self, numbers):
        self.numbers = tuple(numbers)

    @property
    def major(self):
        return self.numbers[0]

    def __eq__(self, other):
        return isinstance(other, Version) and self.numbers == other.numbers

    def __lt__(self, other):
        return self.numbers < other.numbers

    def __hash__(self):
        return hash(self.numbers)

    def __str__(self):
        return ".".join(str(number) for number in self.numbers)

    def __repr__(self):
        return f"Version({self})"


class BadVersion(ValueError):
    """Text that isn't a version."""


def parse_version(text):
    """The Version that text such as "1.4.2" or "2.0" stands for. Raises BadVersion for anything else."""
    parts = text.strip().split(".")
    if not 1 <= len(parts) <= 3:
        raise BadVersion(f"not a version: {text!r}")
    for part in parts:
        if not part.isdigit() or (len(part) > 1 and part[0] == "0"):
            raise BadVersion(f"not a version: {text!r}")
    numbers = [int(part) for part in parts]
    return Version(numbers + [0] * (3 - len(numbers)))


def is_version(text):
    """Whether the text reads as a version."""
    try:
        parse_version(text)
    except BadVersion:
        return False
    return True
