class Bitset:
    # Wrong on purpose: fix counts a bit even when that bit was already 1.
    def __init__(self, size):
        self.size = size
        self.bits = [0] * size
        self.inverted = 0
        self.ones = 0

    def fix(self, idx):
        self.bits[idx] = 1 ^ self.inverted
        self.ones += 1

    def unfix(self, idx):
        if (self.bits[idx] ^ self.inverted) == 1:
            self.bits[idx] = self.inverted
            self.ones -= 1

    def flip(self):
        self.inverted ^= 1
        self.ones = self.size - self.ones

    def all(self):
        return self.ones == self.size

    def one(self):
        return self.ones > 0

    def count(self):
        return self.ones

    def to_string(self):
        return "".join(str(bit ^ self.inverted) for bit in self.bits)
