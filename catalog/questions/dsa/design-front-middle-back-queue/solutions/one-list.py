class FrontMiddleBackQueue:
    def __init__(self):
        self.items = []

    def push_front(self, val):
        place = 0
        self.items.insert(place, val)

    def push_middle(self, val):
        place = len(self.items) // 2
        self.items.insert(place, val)

    def push_back(self, val):
        place = len(self.items)
        self.items.insert(place, val)

    def pop_front(self):
        if not self.items:
            return -1
        place = 0
        return self.items.pop(place)

    def pop_middle(self):
        if not self.items:
            return -1
        place = (len(self.items) - 1) // 2  # the frontmost of the two middle items when the count is even
        return self.items.pop(place)

    def pop_back(self):
        if not self.items:
            return -1
        place = len(self.items) - 1
        return self.items.pop(place)
