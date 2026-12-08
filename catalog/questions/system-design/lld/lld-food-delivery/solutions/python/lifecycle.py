PLACED = "placed"
ACCEPTED = "accepted"
PREPARED = "prepared"
PICKED_UP = "picked_up"
DELIVERED = "delivered"


class Lifecycle:
    """The only moves an order may make: from a status, by an action, to the next status."""

    MOVES = {
        (PLACED, "accept"): ACCEPTED,
        (ACCEPTED, "ready"): PREPARED,
        (PREPARED, "pick_up"): PICKED_UP,
        (PICKED_UP, "deliver"): DELIVERED,
    }

    @staticmethod
    def next(status, action):
        return Lifecycle.MOVES.get((status, action))
