class StreamSet:
    def __init__(self):
        self.items = []

    def add(self, value):
        self.items.append(value)

    def contains(self, value):
        return value in self.items
