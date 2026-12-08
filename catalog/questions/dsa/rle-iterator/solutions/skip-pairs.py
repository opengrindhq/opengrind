class RLEIterator:
    def __init__(self, encoding):
        self.encoding = encoding
        self.pair = 0  # index of the current pair; always even
        self.left = encoding[0]  # elements of that pair not used up yet

    def next(self, n):
        while self.pair < len(self.encoding) and self.left < n:
            n -= self.left
            self.pair += 2
            self.left = self.encoding[self.pair] if self.pair < len(self.encoding) else 0
        if self.pair >= len(self.encoding):
            return -1
        self.left -= n
        return self.encoding[self.pair + 1]
