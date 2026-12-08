class DinnerPlates:
    def __init__(self, capacity):
        self.capacity = capacity
        self.stacks = []

    def push(self, val):
        for stack in self.stacks:
            if len(stack) < self.capacity:
                stack.append(val)
                return
        self.stacks.append([val])

    def pop(self):
        for stack in reversed(self.stacks):
            if stack:
                return stack.pop()
        return -1

    def pop_at_stack(self, index):
        if index < len(self.stacks) and self.stacks[index]:
            return self.stacks[index].pop()
        return -1
