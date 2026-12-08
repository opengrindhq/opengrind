class CombinationIterator:
    def __init__(self, characters, combination_length):
        self.characters = characters
        self.k = combination_length
        self.last = ""

    def _following(self):
        # The smallest combination after the last one returned, found by checking every subset.
        n = len(self.characters)
        best = None
        for mask in range(1 << n):
            if bin(mask).count("1") != self.k:
                continue
            s = "".join(self.characters[i] for i in range(n) if mask >> i & 1)
            if s > self.last and (best is None or s < best):
                best = s
        return best

    def next(self):
        self.last = self._following()
        return self.last

    def has_next(self):
        return self._following() is not None
