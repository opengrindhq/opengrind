"""One object per kind of order. It says what happens to an order once it is placed."""


class Limit:
    def submit(self, book, order):
        book.match(order)
        if order.remaining() > 0:
            book.rest(order)


class ImmediateOrCancel:
    def submit(self, book, order):
        book.match(order)
        if order.remaining() > 0:
            order.cancel()


class FillOrKill:
    def submit(self, book, order):
        if book.available(order) >= order.remaining():
            book.match(order)
        else:
            order.cancel()


KINDS = {"limit": Limit(), "ioc": ImmediateOrCancel(), "fok": FillOrKill()}
