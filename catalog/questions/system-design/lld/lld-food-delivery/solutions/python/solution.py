from dispatch import Dispatch
from order_book import OrderBook
from pricing import Pricing


class FoodDelivery:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.book = OrderBook()
        self.dispatch = Dispatch()
        self.pricing = Pricing()

    def add_restaurant(self, name):
        return self.book.add_restaurant(name)

    def add_item(self, restaurant, item, cents):
        return self.book.add_item(restaurant, item, cents)

    def place_order(self, customer, restaurant, items):
        order = self.book.place(customer, restaurant, items)
        return "" if order is None else order.id

    def accept(self, order):
        return self.book.move(order, "accept")

    def ready(self, order):
        return self.book.move(order, "ready")

    def status(self, order):
        found = self.book.find(order)
        return "" if found is None else found.status

    def add_rider(self, name):
        return self.dispatch.add_rider(name)

    def assign(self, order):
        found = self.book.find(order)
        return "" if found is None else self._rider_name(self.dispatch.assign(found))

    def pick_up(self, order):
        found = self.book.find(order)
        return found is not None and self.dispatch.pick_up(found)

    def deliver(self, order):
        found = self.book.find(order)
        return found is not None and self.dispatch.deliver(found)

    def rider_of(self, order):
        found = self.book.find(order)
        return "" if found is None else self._rider_name(found.rider)

    def free_riders(self):
        return self.dispatch.free_names()

    def set_tax(self, bp):
        self.pricing.set_tax(bp)

    def set_delivery_fee(self, cents):
        self.pricing.set_delivery_fee(cents)

    def add_offer(self, code, percent, cap_cents):
        return self.pricing.add_offer(code, percent, cap_cents)

    def apply_offer(self, order, code):
        found = self.book.find(order)
        offer = self.pricing.offer(code)
        return found is not None and offer is not None and found.use_offer(offer)

    def bill(self, order):
        found = self.book.find(order)
        return -1 if found is None else self.pricing.bill(found).total

    def bill_lines(self, order):
        found = self.book.find(order)
        return [] if found is None else list(self.pricing.bill(found).lines)

    def drop(self, order):
        found = self.book.find(order)
        return "" if found is None else self._rider_name(self.dispatch.drop(found))

    @staticmethod
    def _rider_name(rider):
        return "" if rider is None else rider.name
