from dataclasses import dataclass, field

TYPES = ("single", "double", "suite")
FREE, OCCUPIED, DIRTY = "free", "occupied", "dirty"
BOOKED, IN, OUT, CANCELLED = "booked", "in", "out", "cancelled"


@dataclass
class Room:
    number: str
    kind: str
    status: str = FREE

    def ready(self):
        return self.status == FREE

    def occupy(self):
        self.status = OCCUPIED

    def vacate(self):
        self.status = DIRTY

    def clean(self):
        if self.status != DIRTY:
            return False
        self.status = FREE
        return True


@dataclass
class Charge:
    item: str
    cents: int


@dataclass
class Bill:
    nights: int
    rate: int
    charges: list

    def total(self):
        return self.nights * self.rate + sum(c.cents for c in self.charges)

    def lines(self):
        return [f"room {self.nights} x {self.rate}"] + [f"{c.item} {c.cents}" for c in self.charges]


@dataclass
class Booking:
    id: str
    guest: str
    room: Room
    start: int
    end: int
    state: str = BOOKED
    checked_in: int = 0
    checked_out: int = 0
    charges: list = field(default_factory=list)
    bill: object = None

    def blocks(self, start, end):
        """Whether this booking still holds any night from start up to, not including, end."""
        if self.state == CANCELLED:
            return False
        last = self.checked_out if self.state == OUT else self.end
        return self.start < end and start < last
