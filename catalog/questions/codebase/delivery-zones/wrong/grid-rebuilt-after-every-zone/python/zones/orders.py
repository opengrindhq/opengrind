"""Orders, and the zone each one was delivered from.

An order belongs to the zone that covered its address when it was placed. Zones added later
don't take orders from the past: the kitchen that cooked them has already been paid.
"""


class OrderBook:
    def __init__(self):
        self.zone_of = {}  # order id -> zone id, or "" when no zone covered it
        self.counts = {}  # zone id -> how many orders it has had
        self.turned_away = 0

    def record(self, order, zone_id):
        if order in self.zone_of:
            raise ValueError(f"order {order} was already placed")
        self.zone_of[order] = zone_id
        if zone_id:
            self.counts[zone_id] = self.counts.get(zone_id, 0) + 1
        else:
            self.turned_away += 1

    def count(self, zone_id):
        return self.counts.get(zone_id, 0)

    def busiest(self, k):
        """The k zones with the most orders, most first, ties by id."""
        ranked = sorted(self.counts.items(), key=lambda item: (-item[1], item[0]))
        return [zone_id for zone_id, _ in ranked[:k]]

    def __len__(self):
        return len(self.zone_of)
