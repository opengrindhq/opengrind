from models import Account, Item, Order
from policies import FlatFee, MaxDefaults

TERM_DAYS = 30


class Shop:
    """The one place where stock, accounts and orders change, so every rule is checked once."""

    def __init__(self):
        self.items = {}
        self.accounts = {}
        self.orders = {}
        self.block_policy = MaxDefaults(3)
        self.fee_policy = FlatFee(0)

    def register_user(self, user, limit):
        if not user or limit < 0 or user in self.accounts:
            return False
        self.accounts[user] = Account(user, limit)
        return True

    def add_item(self, name, price, count):
        if not name or price <= 0 or count < 0 or name in self.items:
            return False
        self.items[name] = Item(name, price, count)
        return True

    def buy(self, user, item_name, qty, at):
        account = self.accounts.get(user)
        item = self.items.get(item_name)
        if account is None or item is None or qty <= 0 or self.block_policy.blocks(account):
            return ""
        total = item.price * qty
        if item.stock < qty or total > account.available():
            return ""
        item.stock -= qty
        order = Order(f"O-{len(self.orders) + 1}", user, total, at + TERM_DAYS, total)
        self.orders[order.id] = order
        account.orders.append(order)
        return order.id

    def available_credit(self, user):
        account = self.accounts.get(user)
        return 0 if account is None else account.available()

    def stock_of(self, item_name):
        item = self.items.get(item_name)
        return 0 if item is None else item.stock

    def pay(self, user, cents):
        account = self.accounts.get(user)
        if account is None or cents <= 0:
            return 0
        left = cents
        for order in account.orders:
            if left == 0:
                break
            left -= order.pay(left)
        return cents - left

    def dues(self, user):
        account = self.accounts.get(user)
        return 0 if account is None else account.dues()

    def status_of(self, order_id):
        order = self.orders.get(order_id)
        return "" if order is None else order.status()

    def check_defaults(self, now):
        found = 0
        for order in self.orders.values():
            if order.balance > 0 and not order.defaulted and now > order.due:
                order.defaulted = True
                order.balance += self.fee_policy.fee_for(order)
                self.accounts[order.user].defaults += 1
                found += 1
        return found

    def is_blocked(self, user):
        account = self.accounts.get(user)
        return account is not None and self.block_policy.blocks(account)

    def defaults_of(self, user):
        account = self.accounts.get(user)
        return 0 if account is None else account.defaults

    def set_block_after(self, count):
        if count >= 1:
            self.block_policy = MaxDefaults(count)

    def set_late_fee(self, cents):
        if cents >= 0:
            self.fee_policy = FlatFee(cents)
