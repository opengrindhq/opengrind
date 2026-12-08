class Bitset:
    def __init__(self, size):
        self.bits = [0] * size

    def fix(self, idx):
        self.bits[idx] = 1

    def unfix(self, idx):
        self.bits[idx] = 0

    def flip(self):
        self.bits = [1 - bit for bit in self.bits]

    def all(self):
        return sum(self.bits) == len(self.bits)

    def one(self):
        return sum(self.bits) > 0

    def count(self):
        return sum(self.bits)

    def to_string(self):
        return "".join(str(bit) for bit in self.bits)
