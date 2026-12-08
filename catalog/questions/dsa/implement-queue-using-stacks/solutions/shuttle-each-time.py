class MyQueue:
    def __init__(self):
        self.items = []  # the newest value is on top

    def push(self, x):
        self.items.append(x)

    def _flip(self):
        # Moving everything out reverses it, so the oldest value ends on top of the helper.
        helper = []
        while self.items:
            helper.append(self.items.pop())
        return helper

    def pop(self):
        helper = self._flip()
        value = helper.pop()
        while helper:
            self.items.append(helper.pop())
        return value

    def peek(self):
        helper = self._flip()
        value = helper[-1]
        while helper:
            self.items.append(helper.pop())
        return value

    def empty(self):
        return not self.items
