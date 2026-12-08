from models import Order, Restaurant


class OrderBook:
    """Keeps the restaurants and the orders, and moves an order along its lifecycle."""

    def __init__(self):
        self.restaurants = {}
        self.orders = {}

    def add_restaurant(self, name):
        if not name or name in self.restaurants:
            return False
        self.restaurants[name] = Restaurant(name)
        return True

    def add_item(self, restaurant, item, cents):
        shop = self.restaurants.get(restaurant)
        return shop is not None and shop.add_item(item, cents)

    def place(self, customer, restaurant, items):
        shop = self.restaurants.get(restaurant)
        if not customer or shop is None or not items or not all(shop.has(item) for item in items):
            return None
        order_id = f"O-{len(self.orders) + 1}"
        subtotal = sum(shop.price(item) for item in items)
        self.orders[order_id] = Order(order_id, customer, restaurant, list(items), subtotal)
        return self.orders[order_id]

    def find(self, order_id):
        return self.orders.get(order_id)

    def move(self, order_id, action):
        order = self.orders.get(order_id)
        return order is not None and order.move(action)
