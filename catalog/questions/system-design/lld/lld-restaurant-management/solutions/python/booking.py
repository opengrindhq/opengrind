from dataclasses import dataclass


@dataclass
class Reservation:
    party: str
    size: int
    table: object
    start: int
    end: int


@dataclass
class Waiting:
    party: str
    size: int


class ReservationBook:
    """Holds the open reservations, one for each party, and says whether a table is booked for a time."""

    def __init__(self):
        self.reservations = {}

    def clashes(self, table, start, end):
        return any(r.table is table and r.start < end and start < r.end for r in self.reservations.values())

    def add(self, party, size, table, start, end):
        self.reservations[party] = Reservation(party, size, table, start, end)

    def get(self, party):
        return self.reservations.get(party)

    def has(self, party):
        return party in self.reservations

    def remove(self, party):
        return self.reservations.pop(party, None)


class Waitlist:
    """The parties waiting for a table, first in line first."""

    def __init__(self):
        self.entries = []

    def join(self, party, size):
        self.entries.append(Waiting(party, size))
        return len(self.entries)

    def contains(self, party):
        return any(w.party == party for w in self.entries)

    def remove(self, party):
        for w in self.entries:
            if w.party == party:
                self.entries.remove(w)
                return True
        return False

    def parties(self):
        return [w.party for w in self.entries]

    def first_fitting(self, seats):
        return next((w for w in self.entries if w.size <= seats), None)
