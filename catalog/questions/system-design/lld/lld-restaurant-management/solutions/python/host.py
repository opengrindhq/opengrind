from booking import ReservationBook, Waitlist
from picking import SmallestTable

STAY = 90  # minutes a walk-in is taken to stay


class Host:
    """Decides who goes to which table, using the reservations and the waitlist."""

    def __init__(self, floor):
        self.floor = floor
        self.book = ReservationBook()
        self.waitlist = Waitlist()
        self.picker = SmallestTable()

    def _known(self, party):
        return (self.floor.table_of(party) is not None or self.waitlist.contains(party)
                or self.book.has(party))

    def seat(self, party, size, at):
        if not party or size < 1 or self._known(party):
            return None
        open_tables = [t for t in self.floor.all_tables()
                       if t.party is None and not self.book.clashes(t, at, at + STAY)]
        table = self.picker.pick(open_tables, size)
        if table is not None:
            self.floor.occupy(table, party)
        return table

    def leave(self, party, at):
        table = self.floor.vacate(party)
        if table is None:
            return None
        if not self.book.clashes(table, at, at + STAY):
            waiting = self.waitlist.first_fitting(table.seats)
            if waiting is not None:
                self.waitlist.remove(waiting.party)
                self.floor.occupy(table, waiting.party)
        return table

    def reserve(self, party, size, start, end):
        if not party or size < 1 or end <= start or self._known(party):
            return None
        open_tables = [t for t in self.floor.all_tables() if not self.book.clashes(t, start, end)]
        table = self.picker.pick(open_tables, size)
        if table is not None:
            self.book.add(party, size, table, start, end)
        return table

    def cancel(self, party):
        return self.book.remove(party) is not None

    def seat_reserved(self, party, at):
        reservation = self.book.get(party)
        if reservation is None or at < reservation.start or at >= reservation.end:
            return None
        if reservation.table.party is not None:
            return None
        self.book.remove(party)
        self.floor.occupy(reservation.table, party)
        return reservation.table

    def join(self, party, size):
        if not party or size < 1 or self._known(party):
            return 0
        return self.waitlist.join(party, size)

    def waiting(self):
        return self.waitlist.parties()

    def give_up(self, party):
        return self.waitlist.remove(party)
