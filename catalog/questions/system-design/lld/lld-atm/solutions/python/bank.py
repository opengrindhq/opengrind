from account import Account

DIGITS = "0123456789"


class Bank:
    """The accounts behind the cards, found by card number."""

    def __init__(self):
        self.accounts = {}

    def add_card(self, card, pin, balance):
        pin_ok = len(pin) == 4 and all(c in DIGITS for c in pin)
        if not card or card in self.accounts or not pin_ok or balance < 0:
            return False
        self.accounts[card] = Account(card, pin, balance)
        return True

    def find(self, card):
        return self.accounts.get(card)
