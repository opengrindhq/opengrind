"""The warehouse's stock ledger: the calls the warehouse screens make."""
from . import days, money
from .history import CostHistory
from .lots import Lot, Stock
from .shipments import Shipment


class Move:
    """One recorded move, with what undoing it needs."""

    def __init__(self, kind, day, item=None, **undo):
        self.kind = kind  # "receipt", "shipment", "return" or "count"
        self.day = day
        self.item = item
        self.undo = undo


class InventoryLedger:
    def __init__(self):
        self._stock = {}      # item -> Stock
        self._history = {}    # item -> CostHistory
        self._shipments = []  # shipment number n is self._shipments[n - 1]
        self._moves = []      # every move still standing, oldest first; days are YYYY-MM-DD, so they compare as text

    def receive(self, day, item, quantity, unit_cost):
        """Records a receipt of quantity units of item at unit_cost dollars each. False if nothing was recorded."""
        if quantity < 1 or not self._in_order(day):
            return False
        try:
            mills = money.parse_cost(unit_cost)
        except money.CostError:
            return False
        stock = self._stock_of(item)
        self._moves.append(Move("receipt", day, item, receipt_mills=stock.receipt_mills))
        self._moves[-1].call = ("receive", (day, item, quantity, unit_cost))
        stock.receive(day, quantity, mills)
        return True

    def ship(self, day, items, quantities):
        """Ships quantities[i] units of items[i], oldest stock first, all or nothing.

        Returns the shipment's cost in cents, or -1 if nothing was shipped.
        """
        if not items or len(items) != len(quantities) or not self._in_order(day):
            return -1
        wanted = {}
        for item, quantity in zip(items, quantities):
            if quantity < 1:
                return -1
            wanted[item] = wanted.get(item, 0) + quantity
        if any(self.on_hand(item) < units for item, units in wanted.items()):
            return -1
        shipment = Shipment(len(self._shipments) + 1, day)
        for item, quantity in zip(items, quantities):
            stock = self._stock_of(item)
            first = stock.first
            pieces = stock.take(quantity)
            shipment.add(item, pieces, first)
            self._history_of(item).record(day, sum(piece.cost() for piece in pieces))
        self._shipments.append(shipment)
        self._moves.append(Move("shipment", day))
        self._moves[-1].call = ("ship", (day, items, quantities))
        return shipment.cost()

    def return_units(self, day, shipment, item, quantity):
        """A customer sends back quantity units of item from a shipment, by its number.

        Returns what the units cost, in cents, or -1 if the return was refused.
        """
        if not 1 <= shipment <= len(self._shipments) or not self._in_order(day):
            return -1
        found = self._shipments[shipment - 1]
        if not found.can_return(item, quantity):
            return -1
        stock = self._stock_of(item)
        cost = 0
        back = found.coming_back(item, quantity)
        for piece in back:
            stock.add(Lot(day, piece.units, piece.lot.unit_mills, "return"))
            cost += piece.cost()
        found.returned[item] += quantity
        self._history_of(item).record(day, -cost)
        self._moves.append(Move("return", day, item, shipment=found, quantity=quantity, lots=len(back)))
        self._moves[-1].call = ("return_units", (day, shipment, item, quantity))
        return cost

    def count(self, day, item, counted):
        """A stock count found counted units of item on the shelf, and the ledger is corrected to match.

        Units missing are written off, oldest first; extra units join the shelf at the latest receipt's cost.
        False if nothing was recorded.
        """
        if counted < 0 or not self._in_order(day):
            return False
        stock = self._stock_of(item)
        move = Move("count", day, item)
        if counted < stock.on_hand:
            move.undo = {"first": stock.first, "pieces": stock.take(stock.on_hand - counted)}
        elif counted > stock.on_hand:
            stock.add(Lot(day, counted - stock.on_hand, stock.receipt_mills, "count"))
            move.undo = {"added": True}
        self._moves.append(move)
        move.call = ("count", (day, item, counted))
        return True

    def undo(self):
        """Takes back the latest move still standing and returns its kind, or "" when there is none."""
        if not self._moves:
            return ""
        log = [m.call for m in self._moves[:-1]]
        kind = self._moves[-1].kind
        self.__init__()
        for name, args in log:
            getattr(self, name)(*args)
        return kind

    def _undo_one(self):
        move = self._moves.pop()
        if move.kind == "receipt":
            stock = self._stock[move.item]
            stock.drop_last()
            stock.receipt_mills = move.undo["receipt_mills"]
        elif move.kind == "shipment":
            shipment = self._shipments.pop()
            for item, pieces, first in reversed(shipment.lines):
                self._stock[item].put_back(pieces, first)
                self._history[item].drop_last()
        elif move.kind == "return":
            stock = self._stock[move.item]
            for _ in range(move.undo["lots"]):
                stock.drop_last()
            move.undo["shipment"].returned[move.item] -= move.undo["quantity"]
            self._history[move.item].drop_last()
        elif "pieces" in move.undo:
            self._stock[move.item].put_back(move.undo["pieces"], move.undo["first"])
        elif "added" in move.undo:
            self._stock[move.item].drop_last()
        return move.kind

    def on_hand(self, item):
        stock = self._stock.get(item)
        return 0 if stock is None else stock.on_hand

    def value(self, item):
        """What the item's units on the shelf are worth, in cents."""
        stock = self._stock.get(item)
        return 0 if stock is None else stock.value()

    def cost_of_goods(self, item, start, end):
        """The cost of the item's units shipped from day start to day end, less the cost of its units returned then."""
        history = self._history.get(item)
        if history is None or not days.is_day(start) or not days.is_day(end):
            return 0
        return history.between(start, end)

    def _in_order(self, day):
        """Whether a move on this day can be recorded: a real day, and none before the latest move still standing."""
        return days.is_day(day) and (not self._moves or day >= self._moves[-1].day)

    def _stock_of(self, item):
        if item not in self._stock:
            self._stock[item] = Stock(item)
        return self._stock[item]

    def _history_of(self, item):
        if item not in self._history:
            self._history[item] = CostHistory()
        return self._history[item]
