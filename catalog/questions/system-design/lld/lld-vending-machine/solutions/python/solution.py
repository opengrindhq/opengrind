from cards import CardPayment, Cards
from coins import CoinBox, CoinPayment
from shelf import Shelf


class VendingMachine:
    """The class the tests call. It only passes calls along and turns a refused sale into -1."""

    def __init__(self, slots):
        self.shelf = Shelf(slots)
        self.box = CoinBox()
        self.coins = CoinPayment(self.box)
        self.cards = Cards()

    def restock(self, slot, price, count):
        return self.shelf.restock(slot, price, count)

    def insert_coin(self, cents):
        return self.coins.insert(cents)

    def credit(self):
        return self.coins.total()

    def buy(self, slot):
        return self._told(self.shelf.sell(slot, self.coins))

    def cancel(self):
        return self.coins.refund()

    def stock(self, slot):
        return self.shelf.stock(slot)

    def load_coins(self, cents, count):
        return self.box.load(cents, count)

    def coin_count(self, cents):
        return self.box.count(cents)

    def top_up(self, card, cents):
        return self.cards.top_up(card, cents)

    def buy_with_card(self, slot, card):
        return self._told(self.shelf.sell(slot, CardPayment(self.cards, card)))

    @staticmethod
    def _told(answer):
        return -1 if answer is None else answer
