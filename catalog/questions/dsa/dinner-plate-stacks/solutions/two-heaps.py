import heapq


class DinnerPlates:
    def __init__(self, capacity):
        self.capacity = capacity
        self.stacks = []
        self.has_room = []    # min-heap of stack indices that may have room
        self.has_plates = []  # max-heap (negated) of stack indices that may hold plates

    def push(self, val):
        while self.has_room:
            leftmost = self.has_room[0]
            filled = len(self.stacks[leftmost])
            if filled < self.capacity:
                break
            heapq.heappop(self.has_room)  # full now, so it has no room
        if not self.has_room:
            leftmost = len(self.stacks)
            self.stacks.append([])
            heapq.heappush(self.has_room, leftmost)
        self.stacks[leftmost].append(val)
        heapq.heappush(self.has_plates, -leftmost)

    def pop(self):
        while self.has_plates:
            rightmost = -self.has_plates[0]
            plates = len(self.stacks[rightmost])
            if plates > 0:
                return self._take(rightmost)
            heapq.heappop(self.has_plates)  # empty now, so it has no plates
        return -1

    def pop_at_stack(self, index):
        if index >= len(self.stacks) or not self.stacks[index]:
            return -1
        return self._take(index)

    def _take(self, i):
        value = self.stacks[i].pop()
        heapq.heappush(self.has_room, i)
        return value
