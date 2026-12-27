class StreamSet:
    def __init__(self):
        self.items = []

    def add(self, value):
        self.items.append(value)

    def contains(self, value):
        compared = 0
        for item in self.items:
            compared += 1
            if item == value:
                return True
        return False
