import heapq


class SmallestInfiniteSet:
    # Wrong on purpose: a number that comes out of the heap keeps its mark, so it can't be put back again.
    def __init__(self):
        self.next_free = 1
        self.back = []
        self.in_back = set()

    def pop_smallest(self):
        if self.back:
            return heapq.heappop(self.back)
        num = self.next_free
        self.next_free += 1
        return num

    def add_back(self, num):
        if num < self.next_free and num not in self.in_back:
            heapq.heappush(self.back, num)
            self.in_back.add(num)
