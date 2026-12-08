from dataclasses import dataclass


@dataclass
class Slot:
    """One numbered slot: its price and how many items are left."""

    number: int
    price: int = 0
    count: int = 0

    def restock(self, price, count):
        self.price = price
        self.count += count

    def is_empty(self):
        return self.count == 0

    def take_one(self):
        self.count -= 1


class Shelf:
    """The numbered slots, and the one place an item leaves the machine."""

    def __init__(self, slots):
        self.slots = [Slot(number) for number in range(1, slots + 1)]

    def find(self, number):
        return self.slots[number - 1] if 1 <= number <= len(self.slots) else None

    def restock(self, number, price, count):
        slot = self.find(number)
        if slot is None or price <= 0 or price % 5 != 0 or count <= 0:
            return False
        slot.restock(price, count)
        return True

    def stock(self, number):
        slot = self.find(number)
        return 0 if slot is None else slot.count

    def sell(self, number, payment):
        """Every check first, then the item and the money. None when the sale is refused."""
        slot = self.find(number)
        if slot is None or slot.is_empty() or not payment.can_pay(slot.price):
            return None
        slot.take_one()
        return payment.pay(slot.price)
