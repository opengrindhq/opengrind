class PeekingIterator:
    # Wrong on purpose: has_next asks the wrapped iterator, which is already empty once the last value is held.
    def __init__(self, iterator):
        self.it = iterator
        self.ahead = iterator.next() if iterator.has_next() else None

    def peek(self):
        return self.ahead

    def next(self):
        value = self.ahead
        self.ahead = self.it.next() if self.it.has_next() else None
        return value

    def has_next(self):
        return self.it.has_next()
