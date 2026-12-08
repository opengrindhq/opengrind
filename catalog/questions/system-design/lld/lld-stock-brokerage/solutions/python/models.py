from dataclasses import dataclass

BUY = "buy"
SELL = "sell"


@dataclass
class Order:
    id: str
    side: str
    price: int
    quantity: int
    filled: int = 0
    cancelled: bool = False

    def remaining(self):
        return 0 if self.cancelled else self.quantity - self.filled

    def is_buy(self):
        return self.side == BUY

    def fill(self, amount):
        self.filled += amount

    def cancel(self):
        self.cancelled = True

    def reduce_to(self, remaining):
        self.quantity = self.filled + remaining

    def status(self):
        if self.cancelled:
            return "cancelled"
        if self.filled == self.quantity:
            return "filled"
        return "partial" if self.filled > 0 else "open"


@dataclass
class Trade:
    buy_id: str
    sell_id: str
    quantity: int
    price: int

    def line(self):
        return f"{self.buy_id} {self.sell_id} {self.quantity}@{self.price}"
