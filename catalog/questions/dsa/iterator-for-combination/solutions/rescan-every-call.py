class CombinationIterator:
    def __init__(self, characters, combination_length):
        self.characters = characters
        self.k = combination_length
        self.last = ""

    def _following(self):
        # The smallest combination after the last one returned, found by checking every subset.
        n = len(self.characters)
        masks = (mask for mask in range(1 << n) if bin(mask).count("1") == self.k)
        subsets = ("".join(self.characters[i] for i in range(n) if mask >> i & 1) for mask in masks)
        return min((s for s in subsets if s > self.last), default=None)

    def next(self):
        self.last = self._following()
        return self.last

    def has_next(self):
        return self._following() is not None
