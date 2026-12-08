from ledger import Ledger
from settlement import Settlement
from splits import Splits


class ExpenseBook:
    """The class the tests call. It only passes calls along and turns an invalid request into -1 or False."""

    def __init__(self):
        self.ledger = Ledger()

    def add_expense(self, payer, amount, people):
        return self._log(payer, amount, Splits.equal(payer, amount, people))

    def add_expense_exact(self, payer, amount, people, shares):
        return self._log(payer, amount, Splits.exact(payer, amount, people, shares))

    def add_expense_percent(self, payer, amount, people, percents):
        return self._log(payer, amount, Splits.percent(payer, amount, people, percents))

    def balance(self, person):
        return self.ledger.balance(person)

    def owes(self, debtor, creditor):
        return self.ledger.owes(debtor, creditor)

    def delete_expense(self, id):
        return self.ledger.reverse(id)

    def simplify(self):
        return Settlement.payments(self.ledger.balances())

    def _log(self, payer, amount, shares):
        return -1 if shares is None else self.ledger.record(payer, amount, shares)
