from dataclasses import dataclass


@dataclass(frozen=True)
class Phase:
    """A group of approaches that go green together."""

    approaches: tuple

    def includes(self, approach):
        return approach in self.approaches


class Timing:
    """How long each step lasts, in whole seconds."""

    def __init__(self, green, yellow, clearance):
        self.green = max(1, green)
        self.yellow = max(1, yellow)
        self.clearance = max(0, clearance)
        self.walk = 10
