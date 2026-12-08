"""The warehouse's stock ledger: the calls the warehouse screens make."""
from . import days, money
from .history import CostHistory
from .lots import Lot, Stock
from .shipments import Shipment


class InventoryLedger:
    def __init__(self):
        self._stock = {}      # item -> Stock
        self._history = {}    # item -> CostHistory
        self._shipments = []  # shipment number n is self._shipments[n - 1]
        self._last_day = ""   # the day of the latest move; days are YYYY-MM-DD, so they compare as text

    def receive(self, day, item, quantity, unit_cost):
        """Records a receipt of quantity units of item at unit_cost dollars each. False if nothing was recorded."""
        if quantity < 1 or not self._in_order(day):
            return False
        try:
            mills = money.parse_cost(unit_cost)
        except money.CostError:
            return False
        self._stock_of(item).receive(day, quantity, mills)
        self._last_day = day
        return True

    def ship(self, day, items, quantities):
        """Ships quantities[i] units of items[i], oldest stock first, all or nothing.

        Returns the shipment's cost in cents, or -1 if nothing was shipped.
        """
        if not items or len(items) != len(quantities) or not self._in_order(day):
            return -1
        for item, quantity in zip(items, quantities):
            if quantity < 1 or self.on_hand(item) < quantity:
                return -1
        shipment = Shipment(len(self._shipments) + 1, day)
        for item, quantity in zip(items, quantities):
            pieces = self._stock_of(item).take(quantity)
            shipment.add(item, pieces)
            self._history_of(item).record(day, sum(piece.cost() for piece in pieces))
        self._shipments.append(shipment)
        self._last_day = day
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
        lot = Lot(day, quantity, stock.receipt_mills, "return")
        stock.add(lot)
        found.returned[item] += quantity
        cost = money.piece_cost(quantity, lot.unit_mills)
        self._history_of(item).record(day, -cost)
        self._last_day = day
        return cost

    def count(self, day, item, counted):
        """A stock count found counted units of item on the shelf, and the ledger is corrected to match.

        Units missing are written off, oldest first; extra units join the shelf at the latest receipt's cost.
        False if nothing was recorded.
        """
        if counted < 0 or not self._in_order(day):
            return False
        stock = self._stock_of(item)
        if counted < stock.on_hand:
            stock.take(stock.on_hand - counted)
        elif counted > stock.on_hand:
            stock.add(Lot(day, counted - stock.on_hand, stock.receipt_mills, "count"))
        self._last_day = day
        return True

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
        """Whether a move on this day can be recorded: a real day, and none before the latest move."""
        return days.is_day(day) and day >= self._last_day

    def _stock_of(self, item):
        if item not in self._stock:
            self._stock[item] = Stock(item)
        return self._stock[item]

    def _history_of(self, item):
        if item not in self._history:
            self._history[item] = CostHistory()
        return self._history[item]
