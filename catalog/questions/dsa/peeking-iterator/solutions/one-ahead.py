class PeekingIterator:
    def __init__(self, iterator):
        self.it = iterator
        # The value next() will return, read ahead of time; None once the iterator is empty.
        self.ahead = iterator.next() if iterator.has_next() else None

    def peek(self):
        return self.ahead

    def next(self):
        value = self.ahead
        self.ahead = self.it.next() if self.it.has_next() else None
        return value

    def has_next(self):
        return self.ahead is not None
