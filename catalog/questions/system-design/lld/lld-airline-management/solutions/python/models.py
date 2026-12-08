from dataclasses import dataclass

CABINS = ("business", "economy")  # business rows come first
LETTERS = "ABCD"


@dataclass
class Seat:
    name: str
    cabin: str
    taken: bool = False


@dataclass
class Booking:
    passenger: str
    seat: Seat
    fare_type: str
    paid: int


class Aircraft:
    """A model's seat map: business rows first, then economy, four seats to a row."""

    def __init__(self, model, business_rows, economy_rows):
        self.model = model
        self.business_rows = business_rows
        self.economy_rows = economy_rows

    def make_seats(self):
        rows = {"business": self.business_rows, "economy": self.economy_rows}
        seats = []
        row = 1
        for cabin in CABINS:
            for _ in range(rows[cabin]):
                seats.extend(Seat(f"{row}{letter}", cabin) for letter in LETTERS)
                row += 1
        return seats
