from shop import Shop


class PayLater:
    """The class the tests call. It only passes calls along to the shop."""

    def __init__(self):
        self.shop = Shop()

    def register_user(self, user, limit):
        return self.shop.register_user(user, limit)

    def add_item(self, item, price, count):
        return self.shop.add_item(item, price, count)

    def buy(self, user, item, qty, at):
        return self.shop.buy(user, item, qty, at)

    def available_credit(self, user):
        return self.shop.available_credit(user)

    def stock(self, item):
        return self.shop.stock_of(item)

    def pay(self, user, cents):
        return self.shop.pay(user, cents)

    def dues(self, user):
        return self.shop.dues(user)

    def order_status(self, order):
        return self.shop.status_of(order)

    def check_defaults(self, now):
        return self.shop.check_defaults(now)

    def is_blocked(self, user):
        return self.shop.is_blocked(user)

    def defaults(self, user):
        return self.shop.defaults_of(user)

    def set_block_after(self, count):
        self.shop.set_block_after(count)

    def set_late_fee(self, cents):
        self.shop.set_late_fee(cents)
