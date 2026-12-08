from kinds import KINDS
from levels import BookSide
from models import BUY, SELL, Order, Trade


class OrderBook:
    """Owns both sides, every order ever accepted and the trade log, and does the matching."""

    def __init__(self):
        self.buys = BookSide(True)
        self.sells = BookSide(False)
        self.orders = {}
        self.trades = []

    def submit(self, id, side, price, quantity, kind_name):
        kind = KINDS.get(kind_name)
        if not id or id in self.orders or side not in (BUY, SELL) or price <= 0 or quantity <= 0 or kind is None:
            return None
        order = Order(id, side, price, quantity)
        self.orders[id] = order
        kind.submit(self, order)
        return order

    def match(self, order):
        opposite = self.sells if order.is_buy() else self.buys
        done = 0
        while order.remaining() > 0:
            level = opposite.best()
            if level is None or not self._acceptable(order, level.price):
                break
            resting = level.first()
            quantity = min(order.remaining(), resting.remaining())
            resting.fill(quantity)
            order.fill(quantity)
            done += quantity
            if order.is_buy():
                self.trades.append(Trade(order.id, resting.id, quantity, level.price))
            else:
                self.trades.append(Trade(resting.id, order.id, quantity, level.price))
            if resting.remaining() == 0:
                opposite.remove(resting)
        return done

    def available(self, order):
        opposite = self.sells if order.is_buy() else self.buys
        total = 0
        for level in opposite.ordered():
            if not self._acceptable(order, level.price):
                break
            total += level.quantity()
            if total >= order.remaining():
                return order.remaining()
        return total

    def rest(self, order):
        (self.buys if order.is_buy() else self.sells).add(order)

    def cancel(self, id):
        order = self.orders.get(id)
        if order is None or order.remaining() == 0:
            return False
        (self.buys if order.is_buy() else self.sells).remove(order)
        order.cancel()
        return True

    def reduce_to(self, id, quantity):
        order = self.orders.get(id)
        if order is None or order.remaining() == 0 or quantity < 1 or quantity >= order.remaining():
            return False
        order.reduce_to(quantity)
        return True

    def order(self, id):
        return self.orders.get(id)

    def best_bid(self):
        level = self.buys.best()
        return 0 if level is None else level.price

    def best_ask(self):
        level = self.sells.best()
        return 0 if level is None else level.price

    def depth(self, side, count):
        book_side = self.buys if side == BUY else self.sells if side == SELL else None
        if book_side is None or count <= 0:
            return []
        return book_side.depth(count)

    def trade_lines(self):
        return [trade.line() for trade in self.trades]

    @staticmethod
    def _acceptable(order, level_price):
        return level_price <= order.price if order.is_buy() else level_price >= order.price
