class Peeker:
    def __init__(self, it):
        self.it = it
        self.ahead = it.next() if it.has_next() else None

    def peek(self):
        return self.ahead

    def next(self):
        value = self.ahead
        self.ahead = self.it.next() if self.it.has_next() else None
        return value

    def has_next(self):
        return self.ahead is not None
