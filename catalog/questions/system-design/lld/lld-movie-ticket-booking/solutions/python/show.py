from pricing import PriceList

ROWS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"


class Seat:
    """One seat of one show: its name, row and kind, and the hold and booking that claim it."""

    def __init__(self, name, row):
        self.name = name
        self.row = row
        self.kind = "regular"
        self.hold = None
        self.booking = None

    def is_free(self, now):
        return self.booking is None and (self.hold is None or not self.hold.active_at(now))

    def state(self, now):
        if self.booking is not None:
            return "sold"
        return "free" if self.is_free(now) else "held"


class Show:
    """One showing: its seats by name, in row order, and its prices."""

    def __init__(self, name, rows, per_row):
        self.name = name
        self.seats = {}
        for row in ROWS[:rows]:
            for number in range(1, per_row + 1):
                seat = Seat(f"{row}{number}", row)
                self.seats[seat.name] = seat
        self.prices = PriceList()

    def seat(self, name):
        return self.seats.get(name)

    def free_count(self, now):
        return sum(1 for seat in self.seats.values() if seat.is_free(now))

    def set_row_kind(self, row, kind):
        if not kind:
            return False
        found = False
        for seat in self.seats.values():
            if seat.row == row:
                seat.kind = kind
                found = True
        return found

    def pick(self, names):
        """The seats with these names, or None if the list is empty or a name is missing or repeated."""
        picked = []
        for name in names:
            seat = self.seats.get(name)
            if seat is None or seat in picked:
                return None
            picked.append(seat)
        return picked or None
