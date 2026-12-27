class DinnerPlates:
    def __init__(self, capacity):
        self.capacity = capacity
        self.stacks = []

    def push(self, val):
        for i in range(len(self.stacks)):
            if len(self.stacks[i]) < self.capacity:
                self.stacks[i].append(val)
                return
        self.stacks.append([val])

    def pop(self):
        for i in range(len(self.stacks) - 1, -1, -1):
            if self.stacks[i]:
                return self.stacks[i].pop()
        return -1

    def pop_at_stack(self, index):
        if index < len(self.stacks) and self.stacks[index]:
            return self.stacks[index].pop()
        return -1
