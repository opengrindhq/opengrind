class CombinationIterator:
    # Wrong on purpose: the order follows the bit masks, not the letters.
    def __init__(self, characters, combination_length):
        n = len(characters)
        self.combos = []
        self.pos = 0
        for mask in range(1 << n):
            if bin(mask).count("1") == combination_length:
                self.combos.append("".join(characters[i] for i in range(n) if mask >> i & 1))

    def next(self):
        self.pos += 1
        return self.combos[self.pos - 1]

    def has_next(self):
        return self.pos < len(self.combos)
