MOD = 10**9 + 7


class Fancy:
    def __init__(self):
        self.stored = []  # a value reads as stored * mul + add
        self.mul = 1
        self.add = 0
        self.inv_mul = 1  # modular inverse of mul: multiplying by it undoes mul

    def append(self, val):
        offset = (val - self.add) % MOD  # undo the add first, then the multiply
        self.stored.append(offset * self.inv_mul % MOD)

    def add_all(self, inc):
        self.add = (self.add + inc) % MOD

    def mult_all(self, m):
        self.mul = self.mul * m % MOD
        self.add = self.add * m % MOD
        self.inv_mul = self.inv_mul * pow(m, MOD - 2, MOD) % MOD

    def get_index(self, idx):
        if idx >= len(self.stored):
            return -1
        raw = self.stored[idx] * self.mul + self.add
        return raw % MOD
