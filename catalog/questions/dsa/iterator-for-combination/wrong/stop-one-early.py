class CombinationIterator:
    # Wrong on purpose: a combination is only saved when a next one can be found after it.
    def __init__(self, characters, combination_length):
        n, k = len(characters), combination_length
        self.combos = []
        self.pos = 0
        picks = list(range(k))
        while True:
            i = k - 1
            while i >= 0 and picks[i] == n - k + i:
                i -= 1
            if i < 0:
                break
            self.combos.append("".join(characters[j] for j in picks))
            picks[i] += 1
            for j in range(i + 1, k):
                picks[j] = picks[j - 1] + 1

    def next(self):
        self.pos += 1
        return self.combos[self.pos - 1]

    def has_next(self):
        return self.pos < len(self.combos)
