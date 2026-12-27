MOD = 10**9 + 7


class Fancy:
    # Wrong on purpose: a new value is stored as given, so changes made before it arrived are applied to it as well.
    def __init__(self):
        self.stored = []
        self.mul = 1
        self.add = 0

    def append(self, val):
        self.stored.append(val)

    def add_all(self, inc):
        self.add = (self.add + inc) % MOD

    def mult_all(self, m):
        self.mul = self.mul * m % MOD
        self.add = self.add * m % MOD

    def get_index(self, idx):
        if idx >= len(self.stored):
            return -1
        raw = self.stored[idx] * self.mul + self.add
        return raw % MOD
