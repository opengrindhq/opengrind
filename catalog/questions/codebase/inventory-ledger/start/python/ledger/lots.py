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
        self.on_hand = 0
        self.receipt_mills = 0  # the unit cost of the latest receipt, for counts that find extra units

    def receive(self, day, quantity, unit_mills):
        self.add(Lot(day, quantity, unit_mills, "receipt"))
        self.receipt_mills = unit_mills

    def add(self, lot):
        self.lots.append(lot)
        self.on_hand += lot.left

    def take(self, quantity):
        """Takes units from the oldest lots first and returns the pieces taken. The caller checks there are enough."""
        pieces = []
        wanted = quantity
        for lot in self.lots:
            if wanted == 0:
                break
            if lot.left == 0:
                continue
            units = min(wanted, lot.left)
            lot.left -= units
            wanted -= units
            pieces.append(Piece(lot, units))
        self.on_hand -= quantity
        return pieces

    def value(self):
        """What the units on the shelf are worth, in cents."""
        return sum(lot.left * money.cents(lot.unit_mills) for lot in self.lots)
