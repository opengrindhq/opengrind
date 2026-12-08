class Bitset:
    def __init__(self, size):
        self.size = size
        self.bits = [0] * size  # a real bit is the stored bit xor inverted
        self.inverted = 0      # 1 when every real bit is currently flipped
        self.ones = 0          # how many real bits are 1

    def _assign(self, idx, value):
        if self.bits[idx] ^ self.inverted != value:
            self.bits[idx] = value ^ self.inverted
            self.ones += 1 if value else -1

    def fix(self, idx):
        self._assign(idx, 1)

    def unfix(self, idx):
        self._assign(idx, 0)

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
