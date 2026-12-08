from dataclasses import dataclass, field


@dataclass
class Item:
    name: str
    price: int
    stock: int


@dataclass
class Order:
    id: str
    user: str
    total: int
    due: int
    balance: int
    paid: int = 0
    defaulted: bool = False

    def pay(self, amount):
        applied = min(amount, self.balance)
        self.balance -= applied
        self.paid += applied
        return applied

    def status(self):
        if self.balance == 0:
            return "paid"
        if self.defaulted:
            return "overdue"
        return "partial" if self.paid > 0 else "unpaid"


@dataclass
class Account:
    user: str
    limit: int
    orders: list = field(default_factory=list)
    defaults: int = 0

    def dues(self):
        return sum(order.balance for order in self.orders)

    def available(self):
        return self.limit - self.dues()
