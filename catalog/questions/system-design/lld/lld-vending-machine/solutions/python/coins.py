COINS = (100, 25, 10, 5)  # largest first, the order change is paid in


class CoinBox:
    """The coins the machine holds, and the rule for paying change from them."""

    def __init__(self):
        self.counts = {}

    @staticmethod
    def is_coin(cents):
        return cents in COINS

    def load(self, coin, count):
        if not CoinBox.is_coin(coin) or count <= 0:
            return False
        self.add(coin, count)
        return True

    def add(self, coin, count):
        self.counts[coin] = self.counts.get(coin, 0) + count

    def count(self, coin):
        return self.counts.get(coin, 0)

    def plan(self, amount, extra):
        """How many of each coin pay the amount, largest first, or None if that leaves some unpaid."""
        taken = []
        for coin in COINS:
            take = min(self.count(coin) + extra.count(coin), amount // coin)
            taken.append(take)
            amount -= take * coin
        return taken if amount == 0 else None

    def can_make(self, amount, extra):
        return self.plan(amount, extra) is not None

    def give_change(self, amount):
        for coin, take in zip(COINS, self.plan(amount, [])):
            self.add(coin, -take)


class CoinPayment:
    """The coins put in for the sale in progress. Pays a price from them and gives change from the box."""

    def __init__(self, box):
        self.box = box
        self.inserted = []

    def insert(self, coin):
        if not CoinBox.is_coin(coin):
            return False
        self.inserted.append(coin)
        return True

    def total(self):
        return sum(self.inserted)

    def refund(self):
        total = self.total()
        self.inserted = []
        return total

    def can_pay(self, price):
        return self.total() >= price and self.box.can_make(self.total() - price, self.inserted)

    def pay(self, price):
        change = self.total() - price
        for coin in self.inserted:
            self.box.add(coin, 1)
        self.inserted = []
        self.box.give_change(change)
        return change
