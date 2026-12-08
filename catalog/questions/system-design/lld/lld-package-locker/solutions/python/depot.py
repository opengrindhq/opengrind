from codebook import CodeBook
from models import SIZES, Ticket
from pool import Pool


class Depot:
    """Holds the parcels: one ticket for each, tying a compartment, a code and a deposit time together."""

    def __init__(self, small, medium, large):
        self.pool = Pool(small, medium, large)
        self.codes = CodeBook()
        # In the order the parcels were deposited.
        self.held = {}
        self.hold = 0

    def deposit(self, parcel, size, at):
        if not parcel or parcel in self.held or size not in SIZES:
            return None
        compartment = self.pool.find_free(size)
        if compartment is None:
            return None
        ticket = Ticket(parcel, compartment, at)
        compartment.ticket = ticket
        self.held[parcel] = ticket
        self.codes.issue(ticket)
        return ticket

    def pickup(self, code, at):
        ticket = self.codes.lookup(code)
        if ticket is None or self._expired(ticket, at):
            return None
        self._release(ticket)
        return ticket

    def ticket_for(self, code):
        return self.codes.lookup(code)

    def free_count(self, size):
        return self.pool.free_count(size)

    def set_hold(self, minutes):
        if minutes >= 1:
            self.hold = minutes

    def collect_expired(self, at):
        late = [t for t in self.held.values() if self._expired(t, at)]
        for ticket in late:
            self._release(ticket)
        return [t.parcel for t in late]

    def reissue(self, code, at):
        ticket = self.codes.lookup(code)
        if ticket is None or self._expired(ticket, at):
            return None
        self.codes.revoke(ticket)
        self.codes.issue(ticket)
        return ticket

    def _expired(self, ticket, now):
        return self.hold > 0 and now - ticket.since > self.hold

    def _release(self, ticket):
        ticket.compartment.ticket = None
        del self.held[ticket.parcel]
        self.codes.revoke(ticket)
