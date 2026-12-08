from catalog import Catalog
from models import Cart, Order
from pricing import BuyGetOne, PercentOff, Pricing


class Store:
    """The one place where carts, orders and the shelf change, so every rule is checked once."""

    def __init__(self):
        self.catalog = Catalog()
        self.pricing = Pricing()
        self.carts = {}
        self.orders = {}

    def add_product(self, sku, price, stock):
        return self.catalog.add(sku, price, stock)

    def restock(self, sku, qty):
        return self.catalog.restock(sku, qty)

    def set_price(self, sku, price):
        return self.catalog.set_price(sku, price)

    def stock(self, sku):
        return self.catalog.stock_of(sku)

    def add_to_cart(self, shopper, sku, qty):
        product = self.catalog.find(sku)
        if not shopper or product is None or qty <= 0:
            return False
        cart = self.carts.get(shopper)
        if cart is not None and cart.held:
            return False
        wanted = (0 if cart is None else cart.quantity(sku)) + qty
        if wanted > product.stock:
            return False
        if cart is None:
            cart = self.carts[shopper] = Cart(shopper)
        cart.lines[sku] = cart.quantity(sku) + qty
        return True

    def remove_from_cart(self, shopper, sku):
        cart = self.carts.get(shopper)
        if cart is None or cart.held or sku not in cart.lines:
            return False
        del cart.lines[sku]
        return True

    def cart_lines(self, shopper):
        cart = self.carts.get(shopper)
        return [] if cart is None else [f"{sku} {qty}" for sku, qty in cart.lines.items()]

    def cart_total(self, shopper):
        cart = self.carts.get(shopper)
        return 0 if cart is None else self.pricing.total(cart, self.catalog)

    def checkout(self, shopper):
        cart = self.carts.get(shopper)
        if cart is None or not cart.lines:
            return None
        if not cart.held and not self.catalog.reserve(cart.lines):
            return None
        order_id = f"O-{len(self.orders) + 1}"
        order = Order(order_id, dict(cart.lines), self.pricing.total(cart, self.catalog))
        self.orders[order_id] = order
        cart.lines.clear()
        cart.held = False
        return order

    def order_of(self, order_id):
        return self.orders.get(order_id)

    def cancel_order(self, order_id):
        order = self.orders.get(order_id)
        if order is None or order.status != "paid":
            return False
        self.catalog.release(order.lines)
        order.status = "cancelled"
        return True

    def set_percent_off(self, sku, percent):
        if self.catalog.find(sku) is None or percent < 0 or percent > 100:
            return False
        self.pricing.set_rule(sku, None if percent == 0 else PercentOff(percent))
        return True

    def set_buy_get_one(self, sku, buy):
        if self.catalog.find(sku) is None or buy < 0:
            return False
        self.pricing.set_rule(sku, None if buy == 0 else BuyGetOne(buy))
        return True

    def set_spend_off(self, min_cents, off_cents):
        if min_cents < 0 or off_cents < 0:
            return False
        self.pricing.set_spend_off(min_cents, off_cents)
        return True

    def hold_cart(self, shopper, now, hold_minutes):
        cart = self.carts.get(shopper)
        if cart is None or not cart.lines or cart.held or hold_minutes < 1:
            return False
        if not self.catalog.reserve(cart.lines):
            return False
        cart.held = True
        cart.held_until = now + hold_minutes
        return True

    def release_expired(self, now):
        released = 0
        for cart in self.carts.values():
            if cart.held and cart.held_until <= now:
                self.catalog.release(cart.lines)
                cart.held = False
                released += 1
        return released
