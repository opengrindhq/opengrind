from models import Expense


class Ledger:
    def __init__(self):
        self.expenses = {}
        self.next_id = 1
        self.totals = {}  # person -> cents the group owes them
        self.debt = {}  # (debtor, creditor) -> cents, before a pair is netted against each other

    def record(self, payer, amount, shares):
        expense = Expense(self.next_id, payer, amount, shares)
        self.next_id += 1
        self.expenses[expense.id] = expense
        self._apply(expense, 1)
        return expense.id

    def reverse(self, expense_id):
        expense = self.expenses.get(expense_id)
        if expense is None or not expense.live:
            return False
        self._apply(expense, -1)
        expense.live = False
        return True

    def _apply(self, expense, sign):
        self.totals[expense.payer] = self.totals.get(expense.payer, 0) + sign * expense.amount
        for person, share in expense.shares.items():
            self.totals[person] = self.totals.get(person, 0) - sign * share
            if person != expense.payer:
                key = (person, expense.payer)
                self.debt[key] = self.debt.get(key, 0) + sign * share

    def balance(self, person):
        return self.totals.get(person, 0)

    def owes(self, debtor, creditor):
        return max(0, self.debt.get((debtor, creditor), 0) - self.debt.get((creditor, debtor), 0))

    def balances(self):
        return self.totals
