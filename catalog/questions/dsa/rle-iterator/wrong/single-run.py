class RLEIterator:
    def __init__(self, encoding):
        self.encoding = list(encoding)
        self.pair = 0

    def next(self, n):
        # Wrong on purpose: a request that runs past the current pair gives up with -1 instead of carrying on.
        if self.pair >= len(self.encoding):
            return -1
        if n <= self.encoding[self.pair]:
            self.encoding[self.pair] -= n
            return self.encoding[self.pair + 1]
        self.encoding[self.pair] = 0
        self.pair += 2
        return -1
