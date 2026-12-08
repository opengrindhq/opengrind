class StreamSet:
    def __init__(self):
        self.seen = set()

    def add(self, value):
        self.seen.add(value)

    def contains(self, value):
        return value in self.seen
