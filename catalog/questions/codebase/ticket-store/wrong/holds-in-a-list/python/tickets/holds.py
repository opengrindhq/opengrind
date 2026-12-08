"""Seat holds: a buyer keeps seats for ten minutes while they decide, on the shop's own clock."""

HOLD_SECONDS = 600
MOST_SEATS_HELD = 6  # by one buyer, in one event


class Hold:
    def __init__(self, buyer, event_id, seats, ends):
        self.buyer = buyer
        self.event_id = event_id
        self.seats = set(seats)
        self.ends = ends


class Holds:
    def __init__(self):
        self.now = 0
        self._holds = []

    def holder(self, event_id, seat):
        for hold in self._holds:
            if hold.event_id == event_id and seat in hold.seats:
                return hold.buyer
        return None

    def held_in(self, event_id):
        return sum(len(hold.seats) for hold in self._holds if hold.event_id == event_id)

    def held_by(self, buyer, event_id):
        return sum(len(hold.seats) for hold in self._holds if hold.buyer == buyer and hold.event_id == event_id)

    def hold(self, buyer, event_id, seats):
        self._holds.append(Hold(buyer, event_id, seats, self.now + HOLD_SECONDS))

    def release(self, event_id, seat):
        for hold in self._holds:
            if hold.event_id == event_id and seat in hold.seats:
                hold.seats.discard(seat)
        self._holds = [hold for hold in self._holds if hold.seats]

    def advance(self, seconds):
        self.now += seconds
        self._holds = [hold for hold in self._holds if hold.ends > self.now]
