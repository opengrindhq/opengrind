MOD = 10**9 + 7


class Fancy:
    # Wrong on purpose: values are reduced after each multiplication, but never after an addition.
    def __init__(self):
        self.values = []

    def append(self, val):
        self.values.append(val)

    def add_all(self, inc):
        self.values = [v + inc for v in self.values]

    def mult_all(self, m):
        self.values = [v * m % MOD for v in self.values]

    def get_index(self, idx):
        return self.values[idx] if idx < len(self.values) else -1
