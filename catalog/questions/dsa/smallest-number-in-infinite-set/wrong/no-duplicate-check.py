import heapq


class SmallestInfiniteSet:
    # Wrong on purpose: a number that is already waiting is pushed again.
    def __init__(self):
        self.next_free = 1
        self.back = []

    def pop_smallest(self):
        if self.back:
            return heapq.heappop(self.back)
        num = self.next_free
        self.next_free += 1
        return num

    def add_back(self, num):
        if num < self.next_free:
            heapq.heappush(self.back, num)
