from store import Store


class Shop:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.store = Store()

    def add_product(self, sku, price_cents, stock):
        return self.store.add_product(sku, price_cents, stock)

    def restock(self, sku, qty):
        return self.store.restock(sku, qty)

    def stock(self, sku):
        return self.store.stock(sku)

    def add_to_cart(self, shopper, sku, qty):
        return self.store.add_to_cart(shopper, sku, qty)

    def remove_from_cart(self, shopper, sku):
        return self.store.remove_from_cart(shopper, sku)

    def cart_lines(self, shopper):
        return self.store.cart_lines(shopper)

    def cart_total(self, shopper):
        return self.store.cart_total(shopper)

    def set_price(self, sku, price_cents):
        return self.store.set_price(sku, price_cents)

    def checkout(self, shopper):
        order = self.store.checkout(shopper)
        return "" if order is None else order.id

    def order_total(self, order):
        found = self.store.order_of(order)
        return 0 if found is None else found.total

    def order_status(self, order):
        found = self.store.order_of(order)
        return "" if found is None else found.status

    def cancel_order(self, order):
        return self.store.cancel_order(order)

    def set_percent_off(self, sku, percent):
        return self.store.set_percent_off(sku, percent)

    def set_buy_get_one(self, sku, buy):
        return self.store.set_buy_get_one(sku, buy)

    def set_spend_off(self, min_cents, off_cents):
        return self.store.set_spend_off(min_cents, off_cents)

    def hold_cart(self, shopper, now, hold_minutes):
        return self.store.hold_cart(shopper, now, hold_minutes)

    def release_expired(self, now):
        return self.store.release_expired(now)
