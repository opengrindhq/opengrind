class PeekingIterator:
    def __init__(self, iterator):
        # Drain the iterator into a list once, then walk the list with a position.
        self.values = []
        while iterator.has_next():
            self.values.append(iterator.next())
        self.pos = 0

    def peek(self):
        return self.values[self.pos]

    def next(self):
        value = self.values[self.pos]
        self.pos += 1
        return value

    def has_next(self):
        return self.pos < len(self.values)
