class RLEIterator:
    def __init__(self, encoding):
        self.pairs = [[encoding[i], encoding[i + 1]] for i in range(0, len(encoding), 2)]
        self.current = 0

    def next(self, n):
        last = -1
        while n > 0 and self.current < len(self.pairs):
            pair = self.pairs[self.current]
            if pair[0] == 0:
                self.current += 1
                continue
            pair[0] -= 1
            last = pair[1]
            n -= 1
        return last if n == 0 else -1
