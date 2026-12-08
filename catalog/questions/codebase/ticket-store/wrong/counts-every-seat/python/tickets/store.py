"""The shop's backend: the calls its pages make."""
from . import dates, paging
from .carts import Cart
from .events import Event, EventCatalog
from .holds import MOST_SEATS_HELD, Holds
from .orders import Orders
from .pricing import DiscountCodes


class TicketStore:
    def __init__(self):
        self._events = EventCatalog()
        self._codes = DiscountCodes()
        self._orders = Orders(self._codes)
        self._carts = {}  # buyer -> Cart
        self._holds = Holds()

    def add_event(self, event, when, seats, price):
        """Adds an event with seats numbered from 1, each at price cents. A time that can't be read adds nothing."""
        try:
            starts = dates.parse_time(when)
        except dates.DateError:
            return
        if seats < 1 or price < 0:
            return
        self._events.add(Event(event, when.strip(), starts, seats, price))

    def search(self, start, end, page, size):
        """The ids of the events on one page of a search from day start to day end."""
        try:
            found = self._events.between(start, end)
        except dates.DateError:
            return []
        return [event.id for event in paging.page_of(found, page, size)]

    def add_code(self, code, percent):
        self._codes.add(code, percent)

    def add_to_cart(self, buyer, event, seat):
        """Puts one seat in the buyer's cart.

        False if there is no such seat, it is sold or held by someone else, it is in the cart already, or the cart is full.
        """
        found = self._events.get(event)
        if found is None or not found.has_seat(seat) or not found.is_free(seat):
            return False
        if self._held_by_another(buyer, found, seat):
            return False
        cart = self._cart(buyer)
        if cart.has(found, seat) or cart.is_full():
            return False
        cart.add(found, seat)
        return True

    def remove_from_cart(self, buyer, event, seat):
        """Takes one seat out of the buyer's cart. False if it wasn't there."""
        found = self._events.get(event)
        if found is None:
            return False
        return self._cart(buyer).remove(found, seat)

    def checkout(self, buyer, code):
        """Buys the buyer's cart with a discount code, or "" for none. Returns the cents paid, or -1 if nothing was bought.

        The cart is empty afterwards either way.
        """
        cart = self._cart(buyer)
        blocked = any(self._held_by_another(buyer, event, seat) for event, seat in cart.lines)
        order = None if blocked else self._orders.place(cart, code)
        cart.clear()
        if order is None:
            return -1
        for event, seat in order.seats:
            self._holds.release(event.id, seat)
        return order.paid

    def cancel(self, order):
        """Cancels an order by its number. Returns the cents paid back, or -1 for no such order or one already cancelled."""
        cancelled = self._orders.cancel(order)
        return -1 if cancelled is None else cancelled.paid

    def orders(self, buyer):
        """The numbers of the buyer's orders that haven't been cancelled, oldest first."""
        return [order.number for order in self._orders.of_buyer(buyer) if not order.cancelled]

    def seats_left(self, event):
        """How many of the event's seats are still for sale; 0 for an event we don't have."""
        found = self._events.get(event)
        if found is None:
            return 0
        return sum(1 for number, seat in found.seats.items()
                   if seat.is_free() and self._holds.holder(found.id, number) is None)

    def hold(self, buyer, event, seats):
        """Holds every one of the seats for the buyer for ten minutes, or none of them."""
        found = self._events.get(event)
        if found is None or not seats or len(set(seats)) != len(seats):
            return False
        if self._holds.held_by(buyer, found.id) + len(seats) > MOST_SEATS_HELD:
            return False
        for seat in seats:
            if not found.has_seat(seat) or not found.is_free(seat) or self._holds.holder(found.id, seat) is not None:
                return False
        self._holds.hold(buyer, found.id, seats)
        return True

    def advance(self, seconds):
        """Moves the shop's clock on by some seconds."""
        if seconds > 0:
            self._holds.advance(seconds)

    def _held_by_another(self, buyer, event, seat):
        holder = self._holds.holder(event.id, seat)
        return holder is not None and holder != buyer

    def _cart(self, buyer):
        if buyer not in self._carts:
            self._carts[buyer] = Cart(buyer)
        return self._carts[buyer]
