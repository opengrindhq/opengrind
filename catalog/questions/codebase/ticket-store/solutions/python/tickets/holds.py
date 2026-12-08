"""Seat holds: a buyer keeps seats for ten minutes while they decide, on the shop's own clock."""
import heapq

HOLD_SECONDS = 600
MOST_SEATS_HELD = 6  # by one buyer, in one event


class Holds:
    def __init__(self):
        self.now = 0             # seconds on the shop's clock
        self._holder = {}        # (event id, seat) -> (buyer, hold number)
        self._by_buyer = {}      # (buyer, event id) -> seats they hold there
        self._in_event = {}      # event id -> seats held there
        self._ending = []        # (ends, hold number, event id, seat), soonest first
        self._made = 0

    def holder(self, event_id, seat):
        """Who holds the seat now, or None."""
        held = self._holder.get((event_id, seat))
        return None if held is None else held[0]

    def held_in(self, event_id):
        return self._in_event.get(event_id, 0)

    def held_by(self, buyer, event_id):
        return self._by_buyer.get((buyer, event_id), 0)

    def hold(self, buyer, event_id, seats):
        """Holds the seats for the buyer from now. The caller has checked that none is sold or held."""
        self._made += 1
        ends = self.now + HOLD_SECONDS
        for seat in seats:
            self._holder[(event_id, seat)] = (buyer, self._made)
            heapq.heappush(self._ending, (ends, self._made, event_id, seat))
        self._count(buyer, event_id, len(seats))

    def release(self, event_id, seat):
        """Ends the hold on one seat, if it has one: it was bought, or its time is up."""
        held = self._holder.pop((event_id, seat), None)
        if held is not None:
            self._count(held[0], event_id, -1)

    def advance(self, seconds):
        """Moves the clock on. A hold ends the moment its ten minutes are up."""
        self.now += seconds
        while self._ending and self._ending[0][0] <= self.now:
            _, number, event_id, seat = heapq.heappop(self._ending)
            held = self._holder.get((event_id, seat))
            if held is not None and held[1] == number:
                self.release(event_id, seat)

    def _count(self, buyer, event_id, change):
        key = (buyer, event_id)
        self._by_buyer[key] = self._by_buyer.get(key, 0) + change
        self._in_event[event_id] = self._in_event.get(event_id, 0) + change
