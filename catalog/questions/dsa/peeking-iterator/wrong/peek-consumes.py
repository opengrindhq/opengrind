class PeekingIterator:
    # Wrong on purpose: peek reads the value to look at it, which moves the iterator on.
    def __init__(self, iterator):
        self.it = iterator

    def peek(self):
        return self.it.next()

    def next(self):
        return self.it.next()

    def has_next(self):
        return self.it.has_next()
