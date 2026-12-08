"""One object per kind of account. It says how low a balance may go and what happens at the end of a period."""


class Checking:
    name = "checking"
    takes_limit = True

    def lowest(self, account):
        return -account.limit

    def close_period(self, account, terms):
        """Changes the balance and returns the history line, or returns None when nothing happens."""
        fee = terms.fee_cents
        if fee > 0 and account.balance - fee >= self.lowest(account):
            account.balance -= fee
            return f"fee {fee}"
        return None


class Savings:
    name = "savings"
    takes_limit = False

    def lowest(self, account):
        return 0

    def close_period(self, account, terms):
        interest = account.balance * terms.interest_bp // 10000 if account.balance > 0 else 0
        if interest > 0:
            account.balance += interest
            return f"interest {interest}"
        return None


KINDS = {"checking": Checking(), "savings": Savings()}
