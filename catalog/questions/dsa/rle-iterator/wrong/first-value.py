class RLEIterator:
    def __init__(self, encoding):
        self.encoding = encoding
        self.pair = 0
        self.left = encoding[0]

    def next(self, n):
        # Wrong on purpose: answers with the value where the call starts, not where it ends.
        first = self.encoding[self.pair + 1] if self.pair < len(self.encoding) else -1
        while self.pair < len(self.encoding) and self.left < n:
            n -= self.left
            self.pair += 2
            self.left = self.encoding[self.pair] if self.pair < len(self.encoding) else 0
        if self.pair >= len(self.encoding):
            return -1
        self.left -= n
        return first
