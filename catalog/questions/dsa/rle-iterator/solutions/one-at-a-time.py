class RLEIterator:
    def __init__(self, encoding):
        # Each entry is [elements not used up yet, value].
        self.pairs = [[encoding[i], encoding[i + 1]] for i in range(0, len(encoding), 2)]
        self.current = 0

    def next(self, n):
        want = n
        last = -1
        while want > 0 and self.current < len(self.pairs):
            pair = self.pairs[self.current]
            if pair[0] == 0:
                self.current += 1
                continue
            pair[0] -= 1
            last = pair[1]
            want -= 1
        return last if want == 0 else -1
