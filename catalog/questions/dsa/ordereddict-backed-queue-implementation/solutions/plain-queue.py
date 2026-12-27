class OrderedQueue:
    def __init__(self):
        self.line = []  # every value that joined, in arrival order
        self.head = 0  # the front of the queue; values before it have left

    def enqueue(self, value: int) -> bool:
        for i in range(self.head, len(self.line)):
            waiting = self.line[i]
            if waiting == value:
                return False
        self.line.append(value)
        return True

    def dequeue(self) -> int:
        if self.head == len(self.line):
            return -1
        front = self.line[self.head]
        self.head += 1
        return front

    def contains(self, value: int) -> bool:
        for i in range(self.head, len(self.line)):
            waiting = self.line[i]
            if waiting == value:
                return True
        return False
