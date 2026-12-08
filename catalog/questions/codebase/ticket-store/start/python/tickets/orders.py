"""Orders: what a checkout bought, what was paid for it, and cancelling it."""


class Order:
    def __init__(self, number, buyer, seats, paid):
        self.number = number
        self.buyer = buyer
        self.seats = seats  # (event, seat number), as they were in the cart
        self.paid = paid    # in cents
        self.cancelled = False


class Orders:
    def __init__(self, codes):
        self._codes = codes
        self._placed = []  # order n is self._placed[n - 1]
        self._by_buyer = {}  # buyer -> their orders, oldest first

    def place(self, cart, code):
        """Buys every seat in the cart, or none of them.

        Returns the new order, or None when the cart is empty or one of its seats has been sold since it was added.
        """
        if cart.is_empty():
            return None
        if any(not event.is_free(number) for event, number in cart.lines):
            return None
        subtotal = cart.total(self._codes, code)
        paid = self._codes.apply(code, subtotal)
        order = Order(len(self._placed) + 1, cart.buyer, list(cart.lines), paid)
        for event, number in order.seats:
            event.sell(number, order.number)
        self._placed.append(order)
        self._by_buyer.setdefault(order.buyer, []).append(order)
        return order

    def get(self, number):
        if 1 <= number <= len(self._placed):
            return self._placed[number - 1]
        return None

    def of_buyer(self, buyer):
        return self._by_buyer.get(buyer, [])

    def cancel(self, number):
        """Cancels an order and puts its seats back on sale. Returns the order, or None if there is nothing to cancel."""
        order = self.get(number)
        if order is None or order.cancelled:
            return None
        for event, seat in order.seats:
            event.release(seat)
        order.cancelled = True
        return order
