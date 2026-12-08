from kinds import KINDS
from models import Account, Terms


class Ledger:
    """The one place where balances change, so every rule is checked once."""

    def __init__(self):
        self.accounts = {}
        self.terms = Terms()
        self.ended = set()

    def open(self, owner, kind_name):
        kind = KINDS.get(kind_name)
        if not owner or kind is None:
            return ""
        account_id = f"A-{len(self.accounts) + 1}"
        self.accounts[account_id] = Account(account_id, owner, kind)
        return account_id

    def deposit(self, account_id, cents):
        account = self.accounts.get(account_id)
        if account is None or account.frozen or cents <= 0:
            return False
        account.balance += cents
        account.history.append(f"deposit {cents}")
        return True

    def withdraw(self, account_id, cents):
        account = self.accounts.get(account_id)
        if account is None or account.frozen or cents <= 0 or not account.can_pay(cents):
            return False
        account.balance -= cents
        account.history.append(f"withdraw {cents}")
        return True

    def transfer(self, source_id, target_id, cents):
        source, target = self.accounts.get(source_id), self.accounts.get(target_id)
        if source is None or target is None or source is target or cents <= 0:
            return False
        if source.frozen or target.frozen or not source.can_pay(cents):
            return False
        source.balance -= cents
        target.balance += cents
        source.history.append(f"out {cents} {target.id}")
        target.history.append(f"in {cents} {source.id}")
        return True

    def balance(self, account_id):
        account = self.accounts.get(account_id)
        return 0 if account is None else account.balance

    def history(self, account_id):
        account = self.accounts.get(account_id)
        return [] if account is None else list(account.history)

    def set_limit(self, account_id, cents):
        account = self.accounts.get(account_id)
        if account is None or not account.kind.takes_limit or cents < 0:
            return False
        account.limit = cents
        return True

    def set_terms(self, interest_bp, fee_cents):
        if interest_bp >= 0 and fee_cents >= 0:
            self.terms = Terms(interest_bp, fee_cents)

    def end_period(self, period):
        if period < 1 or period in self.ended:
            return 0
        self.ended.add(period)
        changed = 0
        for account in self.accounts.values():
            if account.frozen:
                continue
            line = account.kind.close_period(account, self.terms)
            if line is not None:
                account.history.append(line)
                changed += 1
        return changed

    def set_frozen(self, account_id, frozen):
        account = self.accounts.get(account_id)
        if account is None or account.frozen == frozen:
            return False
        account.frozen = frozen
        return True
