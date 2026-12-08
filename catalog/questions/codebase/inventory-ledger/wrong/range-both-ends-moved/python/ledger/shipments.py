"""Shipments: what each one took from the shelf, so that returns can be checked against it."""
from .lots import Piece


class Shipment:
    def __init__(self, number, day):
        self.number = number
        self.day = day
        self.pieces = {}    # item -> the pieces its lines took, in the order they were taken
        self.returned = {}  # item -> units of it returned so far
        self.lines = []     # (item, pieces, where the stock's first lot was), one per line, for undo

    def add(self, item, pieces, first):
        """Adds what one line of the shipment took; first is where the item's first lot with units left was before."""
        self.pieces.setdefault(item, []).extend(pieces)
        self.returned.setdefault(item, 0)
        self.lines.append((item, pieces, first))

    def shipped(self, item):
        return sum(piece.units for piece in self.pieces.get(item, []))

    def can_return(self, item, quantity):
        """Whether quantity units of item can still come back from this shipment."""
        if item not in self.pieces or quantity < 1:
            return False
        return quantity <= self.shipped(item) - self.returned[item]

    def coming_back(self, item, quantity):
        """What a return of quantity units brings back, one piece per lot: the units taken last come back first."""
        skip = self.returned[item]
        out = []
        for piece in reversed(self.pieces[item]):
            if quantity == 0:
                break
            if skip >= piece.units:
                skip -= piece.units
                continue
            units = min(piece.units - skip, quantity)
            skip = 0
            if out and out[-1].lot is piece.lot:
                out[-1] = Piece(piece.lot, out[-1].units + units)
            else:
                out.append(Piece(piece.lot, units))
            quantity -= units
        return out

    def cost(self):
        return sum(piece.cost() for pieces in self.pieces.values() for piece in pieces)
