class RLEIterator:
    def __init__(self, encoding):
        self.encoding = encoding
        self.pair = 0  # index of the current pair; always even
        self.left = encoding[0]  # elements of that pair not used up yet

    def next(self, n):
        want = n
        while self.pair < len(self.encoding) and self.left < want:
            want -= self.left
            self.pair += 2
            self.left = self.encoding[self.pair] if self.pair < len(self.encoding) else 0
        if self.pair >= len(self.encoding):
            answer = -1
        else:
            self.left -= want
            answer = self.encoding[self.pair + 1]
        return answer
