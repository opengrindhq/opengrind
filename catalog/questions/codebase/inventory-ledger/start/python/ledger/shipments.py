"""Shipments: what each one took from the shelf, so that returns can be checked against it."""


class Shipment:
    def __init__(self, number, day):
        self.number = number
        self.day = day
        self.pieces = {}    # item -> the pieces its lines took, in the order they were taken
        self.returned = {}  # item -> units of it returned so far

    def add(self, item, pieces):
        """Adds what one line of the shipment took."""
        self.pieces.setdefault(item, []).extend(pieces)
        self.returned.setdefault(item, 0)

    def shipped(self, item):
        return sum(piece.units for piece in self.pieces.get(item, []))

    def can_return(self, item, quantity):
        """Whether quantity units of item can still come back from this shipment."""
        if item not in self.pieces or quantity < 1:
            return False
        return quantity <= self.shipped(item) - self.returned[item]

    def cost(self):
        return sum(piece.cost() for pieces in self.pieces.values() for piece in pieces)
