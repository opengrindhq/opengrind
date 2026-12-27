class Bank:
    # Wrong on purpose: the money leaves the first account before the second account is checked.
    def __init__(self, balance):
        self.balance = list(balance)

    def _exists(self, account):
        return 1 <= account <= len(self.balance)

    def transfer(self, account1, account2, money):
        if not self._exists(account1):
            return False
        source = account1 - 1
        if self.balance[source] < money:
            return False
        self.balance[source] -= money
        if not self._exists(account2):
            return False
        target = account2 - 1
        self.balance[target] += money
        return True

    def deposit(self, account, money):
        if not self._exists(account):
            return False
        index = account - 1
        self.balance[index] += money
        return True

    def withdraw(self, account, money):
        if not self._exists(account):
            return False
        index = account - 1
        if self.balance[index] < money:
            return False
        self.balance[index] -= money
        return True
