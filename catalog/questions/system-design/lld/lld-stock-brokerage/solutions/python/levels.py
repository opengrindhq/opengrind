from collections import deque


class PriceLevel:
    """The orders waiting at one price, oldest first."""

    def __init__(self, price):
        self.price = price
        self.orders = deque()

    def add(self, order):
        self.orders.append(order)

    def first(self):
        return self.orders[0]

    def remove(self, order):
        self.orders.remove(order)

    def quantity(self):
        return sum(o.remaining() for o in self.orders)

    def is_empty(self):
        return not self.orders


class BookSide:
    """All the waiting orders of one side, by price, best price first."""

    def __init__(self, buy):
        self.buy = buy
        self.levels = {}

    def add(self, order):
        level = self.levels.get(order.price)
        if level is None:
            level = PriceLevel(order.price)
            self.levels[order.price] = level
        level.add(order)

    def remove(self, order):
        level = self.levels[order.price]
        level.remove(order)
        if level.is_empty():
            del self.levels[order.price]

    def ordered(self):
        return [self.levels[p] for p in sorted(self.levels, reverse=self.buy)]

    def best(self):
        if not self.levels:
            return None
        return self.levels[max(self.levels) if self.buy else min(self.levels)]

    def depth(self, count):
        return [f"{level.price}x{level.quantity()}" for level in self.ordered()[:count]]
