class Cards:
    """The balance of every prepaid card, by name."""

    def __init__(self):
        self.balances = {}

    def top_up(self, card, cents):
        if not card or cents <= 0:
            return False
        self.balances[card] = self.balances.get(card, 0) + cents
        return True

    def has(self, card):
        return card in self.balances

    def balance_of(self, card):
        return self.balances.get(card, 0)

    def charge(self, card, cents):
        self.balances[card] -= cents


class CardPayment:
    """Pays a price from one card's balance. No coins move."""

    def __init__(self, cards, card):
        self.cards = cards
        self.card = card

    def can_pay(self, price):
        return self.cards.has(self.card) and self.cards.balance_of(self.card) >= price

    def pay(self, price):
        self.cards.charge(self.card, price)
        return self.cards.balance_of(self.card)
