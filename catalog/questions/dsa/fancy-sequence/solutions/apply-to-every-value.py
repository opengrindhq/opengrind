MOD = 10**9 + 7


class Fancy:
    def __init__(self):
        self.values = []

    def append(self, val):
        self.values.append(val)

    def add_all(self, inc):
        for i in range(len(self.values)):
            self.values[i] = (self.values[i] + inc) % MOD

    def mult_all(self, m):
        for i in range(len(self.values)):
            self.values[i] = self.values[i] * m % MOD

    def get_index(self, idx):
        return self.values[idx] if idx < len(self.values) else -1
