class RLEIterator:
    def __init__(self, encoding):
        self.encoding = encoding
        self.pair = 0
        self.left = encoding[0]

    def next(self, n):
        # Wrong on purpose: a pair used up exactly is passed over too, so the call answers from the next pair.
        while self.pair < len(self.encoding) and self.left <= n:
            n -= self.left
            self.pair += 2
            self.left = self.encoding[self.pair] if self.pair < len(self.encoding) else 0
        if self.pair >= len(self.encoding):
            return -1
        self.left -= n
        return self.encoding[self.pair + 1]
