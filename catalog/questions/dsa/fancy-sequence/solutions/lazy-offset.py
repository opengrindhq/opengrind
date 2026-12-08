MOD = 10**9 + 7


class Fancy:
    def __init__(self):
        # Each stored value is undone by the current pair, so one multiplier and one addend update them all.
        self.stored = []
        self.mul = 1
        self.add = 0
        self.inv_mul = 1  # modular inverse of mul

    def append(self, val):
        self.stored.append((val - self.add) * self.inv_mul % MOD)

    def add_all(self, inc):
        self.add = (self.add + inc) % MOD

    def mult_all(self, m):
        self.mul = self.mul * m % MOD
        self.add = self.add * m % MOD
        self.inv_mul = self.inv_mul * pow(m, MOD - 2, MOD) % MOD

    def get_index(self, idx):
        if idx >= len(self.stored):
            return -1
        return (self.stored[idx] * self.mul + self.add) % MOD
