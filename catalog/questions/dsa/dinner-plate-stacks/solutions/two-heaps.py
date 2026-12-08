import heapq


class DinnerPlates:
    def __init__(self, capacity):
        self.capacity = capacity
        self.stacks = []
        self.has_room = []    # min-heap of stack indices that may have room
        self.has_plates = []  # max-heap (negated) of stack indices that may hold plates

    def push(self, val):
        while self.has_room and len(self.stacks[self.has_room[0]]) == self.capacity:
            heapq.heappop(self.has_room)
        if not self.has_room:
            self.stacks.append([])
            heapq.heappush(self.has_room, len(self.stacks) - 1)
        i = self.has_room[0]
        self.stacks[i].append(val)
        heapq.heappush(self.has_plates, -i)

    def pop(self):
        while self.has_plates and not self.stacks[-self.has_plates[0]]:
            heapq.heappop(self.has_plates)
        if not self.has_plates:
            return -1
        return self._take(-self.has_plates[0])

    def pop_at_stack(self, index):
        if index >= len(self.stacks) or not self.stacks[index]:
            return -1
        return self._take(index)

    def _take(self, i):
        value = self.stacks[i].pop()
        heapq.heappush(self.has_room, i)
        return value
