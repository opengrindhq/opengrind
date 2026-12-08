from ledger import Ledger
from payments import Payments
from wallets import Wallets


class DigitalWallet:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.wallets = Wallets()
        self.ledger = Ledger()
        self.payments = Payments(self.wallets, self.ledger)

    def create_wallet(self, owner):
        return self.wallets.create(owner)

    def balance(self, wallet):
        found = self.wallets.find(wallet)
        return 0 if found is None else found.balance

    def link_card(self, wallet, card):
        return self.wallets.link_card(wallet, card)

    def top_up(self, wallet, card, paisa):
        return self.payments.top_up(wallet, card, paisa)

    def transfer(self, source, target, paisa, ref):
        return self.payments.transfer(source, target, paisa, ref)

    def history(self, wallet):
        if self.wallets.find(wallet) is None:
            return []
        return self.ledger.history(wallet)

    def failures(self):
        return self.payments.failures()

    def books_balance(self):
        return self.payments.books_balance()

    def begin_transfer(self, thread, source, target, paisa, ref):
        return self.payments.begin_transfer(thread, source, target, paisa, ref)

    def commit_transfer(self, thread):
        return self.payments.commit_transfer(thread)

    def version(self, wallet):
        found = self.wallets.find(wallet)
        return 0 if found is None else found.version
