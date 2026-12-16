from enum import Enum


class Direction(Enum):
    """Which way a car goes. The value is the word a caller reads."""

    UP = "up"
    DOWN = "down"
    IDLE = "idle"


class Car:
    """One car: where it is, which way it goes and the floors it still has to stop at."""

    def __init__(self, id):
        self.id = id
        self.floor = 0
        self.direction = Direction.IDLE
        self.stops = set()

    def press(self, target):
        if target == self.floor:
            return False
        self.stops.add(target)
        if self.direction == Direction.IDLE:
            self.direction = Direction.UP if target > self.floor else Direction.DOWN
        return True

    def step(self):
        if not self.stops:
            return
        self.floor += 1 if self.direction == Direction.UP else -1
        self.stops.discard(self.floor)
        self._settle()

    def _settle(self):
        if not self.stops:
            self.direction = Direction.IDLE
            return
        if self.direction == Direction.UP:
            ahead = max(self.stops) > self.floor
        else:
            ahead = min(self.stops) < self.floor
        if not ahead:
            self.direction = Direction.DOWN if self.direction == Direction.UP else Direction.UP

    def order(self):
        above = sorted(s for s in self.stops if s > self.floor)
        below = sorted((s for s in self.stops if s < self.floor), reverse=True)
        if self.direction == Direction.UP:
            return above + below
        if self.direction == Direction.DOWN:
            return below + above
        return []

    def cost(self, target):
        if target == self.floor:
            return 0
        if self.direction == Direction.IDLE:
            return abs(target - self.floor)
        ahead = target > self.floor if self.direction == Direction.UP else target < self.floor
        if ahead:
            return abs(target - self.floor)
        far = max(self.stops) if self.direction == Direction.UP else min(self.stops)
        return abs(far - self.floor) + abs(far - target)

    def load(self):
        return len(self.stops)
