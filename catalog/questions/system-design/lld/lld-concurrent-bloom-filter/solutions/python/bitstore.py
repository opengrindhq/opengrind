class BitStore:
    """The bits, packed 8 to a word. A real one sets a word with compare-and-set; here a changed word counts one retry."""

    def __init__(self, bits):
        self.words = [0] * ((bits + 7) // 8)
        self.retried = 0

    def get(self, word):
        return self.words[word]

    def has(self, position):
        return ((self.words[position // 8] >> (position % 8)) & 1) == 1

    def set_bits(self, word, mask, seen):
        current = self.words[word]
        if (current & mask) == mask:
            return 0
        if current != seen:
            self.retried += 1
        self.words[word] = current | mask
        return bin(mask & ~current).count("1")

    def count_set(self):
        return sum(bin(w).count("1") for w in self.words)

    def retries(self):
        return self.retried
