from dataclasses import dataclass

MATCHED, ARRIVED, RIDING, DONE, CANCELLED = "matched", "arrived", "riding", "done", "cancelled"


@dataclass(eq=False)
class Driver:
    """One driver: where they are, whether they take trips, and the trip they are on."""

    name: str
    x: int
    y: int
    online: bool = True
    trip: object = None

    def is_free(self):
        return self.online and self.trip is None

    def distance_to(self, x, y):
        return abs(self.x - x) + abs(self.y - y)

    def move_to(self, x, y):
        steps = self.distance_to(x, y)
        self.x, self.y = x, y
        if self.trip is not None:
            self.trip.record_move(steps)


@dataclass(eq=False)
class Trip:
    """One trip and its life from match to drop-off. Each step checks the state it starts from."""

    id: str
    rider: str
    driver: Driver
    state: str = MATCHED
    arrived_at: int = -1
    picked_up_at: int = -1
    dropped_off_at: int = -1
    distance: int = -1  # -1 until pick-up
    fare: int = -1  # -1 until drop-off

    def arrive(self, at):
        if self.state != MATCHED:
            return False
        self.state, self.arrived_at = ARRIVED, at
        return True

    def pick_up(self, at):
        if self.state not in (MATCHED, ARRIVED):
            return False
        self.state, self.picked_up_at, self.distance = RIDING, at, 0
        return True

    def drop_off(self, at):
        if self.state != RIDING:
            return False
        self.state, self.dropped_off_at = DONE, at
        return True

    def cancel(self):
        if self.state not in (MATCHED, ARRIVED):
            return False
        self.state = CANCELLED
        return True

    def record_move(self, steps):
        if self.state == RIDING:
            self.distance += steps
