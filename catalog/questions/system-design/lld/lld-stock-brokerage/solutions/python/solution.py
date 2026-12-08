from orderbook import OrderBook


class Exchange:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.book = OrderBook()

    def place(self, id, side, price, quantity):
        return self.place_typed(id, side, price, quantity, "limit")

    def place_typed(self, id, side, price, quantity, kind):
        order = self.book.submit(id, side, price, quantity, kind)
        return -1 if order is None else order.filled

    def trades(self):
        return self.book.trade_lines()

    def best_bid(self):
        return self.book.best_bid()

    def best_ask(self):
        return self.book.best_ask()

    def depth(self, side, levels):
        return self.book.depth(side, levels)

    def cancel(self, id):
        return self.book.cancel(id)

    def status(self, id):
        order = self.book.order(id)
        return "" if order is None else order.status()

    def remaining(self, id):
        order = self.book.order(id)
        return -1 if order is None else order.remaining()

    def filled_qty(self, id):
        order = self.book.order(id)
        return -1 if order is None else order.filled

    def reduce_to(self, id, quantity):
        return self.book.reduce_to(id, quantity)
