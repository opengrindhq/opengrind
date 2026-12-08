from dataclasses import dataclass

MAX_EXTRA = 2  # extra turns one player may have in a row


@dataclass
class Player:
    number: int
    square: int = 0


class TurnOrder:
    """Says whose turn it is, and who goes next after a roll."""

    def __init__(self, count):
        self.count = count
        self.index = 0
        self.extra_on = 0
        self.streak = 0

    def current(self):
        return self.index

    def set_extra_on(self, total):
        self.extra_on = total

    def advance(self, steps):
        if self.extra_on > 0 and steps == self.extra_on and self.streak < MAX_EXTRA:
            self.streak += 1
            return
        self.streak = 0
        self.index = (self.index + 1) % self.count
