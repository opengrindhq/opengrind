class StreamSet:
    # Wrong on purpose: only the most recent arrival is remembered.
    def __init__(self):
        self.last = None

    def add(self, value):
        self.last = value

    def contains(self, value):
        return value == self.last
