class Bank:
    # Wrong on purpose: the funds check demands more money than the request takes out.
    def __init__(self, balance):
        self.balance = list(balance)

    def _exists(self, account):
        return 1 <= account <= len(self.balance)

    def transfer(self, account1, account2, money):
        if not (self._exists(account1) and self._exists(account2)):
            return False
        if self.balance[account1 - 1] <= money:
            return False
        self.balance[account1 - 1] -= money
        self.balance[account2 - 1] += money
        return True

    def deposit(self, account, money):
        if not self._exists(account):
            return False
        self.balance[account - 1] += money
        return True

    def withdraw(self, account, money):
        if not self._exists(account) or self.balance[account - 1] <= money:
            return False
        self.balance[account - 1] -= money
        return True
