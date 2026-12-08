class FrontMiddleBackQueue:
    def __init__(self):
        self.items = []

    def push_front(self, val):
        self.items.insert(0, val)

    def push_middle(self, val):
        self.items.insert(len(self.items) // 2, val)

    def push_back(self, val):
        self.items.append(val)

    def pop_front(self):
        return self.items.pop(0) if self.items else -1

    def pop_middle(self):
        # Wrong on purpose: for an even count this takes the back of the two middle items.
        if not self.items:
            return -1
        return self.items.pop(len(self.items) // 2)

    def pop_back(self):
        return self.items.pop() if self.items else -1
