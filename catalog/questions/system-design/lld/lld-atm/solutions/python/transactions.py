"""One class per thing a customer can do once the PIN is right. Each returns its own kind of answer."""


class BalanceInquiry:
    def execute(self, account, cash):
        return account.balance


class Withdrawal:
    """Pays an amount in notes, only if the account can afford it and the machine can make it exactly."""

    def __init__(self, amount):
        self.amount = amount

    def execute(self, account, cash):
        if not account.can_pay(self.amount):
            return []
        plan = cash.plan(self.amount)
        if plan is None:
            return []
        cash.take(plan)
        account.debit(self.amount)
        return plan


class Deposit:
    """Puts notes into the machine and their value into the account."""

    def __init__(self, note, count):
        self.note = note
        self.count = count

    def execute(self, account, cash):
        if not cash.load(self.note, self.count):
            return False
        account.credit(self.note * self.count)
        return True


class Transfer:
    """Moves money to another account. No notes move."""

    def __init__(self, target, amount):
        self.target = target
        self.amount = amount

    def execute(self, account, cash):
        if self.target is None or self.target is account or not account.can_pay(self.amount):
            return False
        account.debit(self.amount)
        self.target.credit(self.amount)
        return True
