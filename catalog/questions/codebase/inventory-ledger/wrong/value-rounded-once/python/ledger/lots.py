"""The stock of one item: its lots in the order they joined the shelf, and taking from the oldest."""
from . import money


class Lot:
    """Units that joined the shelf together at one unit cost: a receipt, a return, or extra units a count found."""

    def __init__(self, day, quantity, unit_mills, source):
        self.day = day
        self.quantity = quantity
        self.left = quantity
        self.unit_mills = unit_mills
        self.source = source  # "receipt", "return" or "count"

    def __repr__(self):
        return f"Lot({self.day}, {self.left}/{self.quantity} at {self.unit_mills} mills, {self.source})"


class Piece:
    """Units that one line of a move took from one lot."""

    def __init__(self, lot, units):
        self.lot = lot
        self.units = units

    def cost(self):
        return money.piece_cost(self.units, self.lot.unit_mills)


class Stock:
    def __init__(self, item):
        self.item = item
        self.lots = []          # oldest first; a used-up lot stays, so the stock report can show where units went
        self.first = 0          # every lot before this one is used up, and every lot from it on has units left
        self.on_hand = 0
        self.worth = 0          # what the units on the shelf are worth, in cents, kept up to date by every change
        self.receipt_mills = 0  # the unit cost of the latest receipt, for counts that find extra units

    def receive(self, day, quantity, unit_mills):
        self.add(Lot(day, quantity, unit_mills, "receipt"))
        self.receipt_mills = unit_mills

    def add(self, lot):
        self.lots.append(lot)
        self.on_hand += lot.left
        self.worth += money.piece_cost(lot.left, lot.unit_mills)

    def drop_last(self):
        """Takes the newest lot off the shelf, when the move that added it is undone. Nothing has been taken from it."""
        lot = self.lots.pop()
        self.on_hand -= lot.left
        self.worth -= money.piece_cost(lot.left, lot.unit_mills)

    def take(self, quantity):
        """Takes units from the oldest lots first and returns the pieces taken. The caller checks there are enough."""
        pieces = []
        while quantity > 0:
            lot = self.lots[self.first]
            units = min(quantity, lot.left)
            self._set_left(lot, lot.left - units)
            quantity -= units
            pieces.append(Piece(lot, units))
            if lot.left == 0:
                self.first += 1
        return pieces

    def put_back(self, pieces, first):
        """Puts taken pieces back in the lots they came from, undoing a take that started with self.first at first."""
        for piece in reversed(pieces):
            self._set_left(piece.lot, piece.lot.left + piece.units)
        self.first = first

    def value(self):
        """What the units on the shelf are worth, in cents."""
        return money.cents(sum(lot.left * lot.unit_mills for lot in self.lots[self.first:]))

    def _set_left(self, lot, left):
        self.on_hand += left - lot.left
        self.worth += money.piece_cost(left, lot.unit_mills) - money.piece_cost(lot.left, lot.unit_mills)
        lot.left = left
