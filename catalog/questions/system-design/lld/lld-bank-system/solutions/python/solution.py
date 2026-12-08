from ledger import Ledger


class Bank:
    """The class the tests call. It only passes calls along to the ledger."""

    def __init__(self):
        self.ledger = Ledger()

    def open_account(self, owner):
        return self.ledger.open(owner, "checking")

    def open_account_of(self, owner, kind):
        return self.ledger.open(owner, kind)

    def deposit(self, account, cents):
        return self.ledger.deposit(account, cents)

    def withdraw(self, account, cents):
        return self.ledger.withdraw(account, cents)

    def balance(self, account):
        return self.ledger.balance(account)

    def transfer(self, source, target, cents):
        return self.ledger.transfer(source, target, cents)

    def history(self, account):
        return self.ledger.history(account)

    def set_limit(self, account, cents):
        return self.ledger.set_limit(account, cents)

    def set_terms(self, interest_bp, fee_cents):
        self.ledger.set_terms(interest_bp, fee_cents)

    def end_period(self, period):
        return self.ledger.end_period(period)

    def freeze(self, account):
        return self.ledger.set_frozen(account, True)

    def unfreeze(self, account):
        return self.ledger.set_frozen(account, False)
