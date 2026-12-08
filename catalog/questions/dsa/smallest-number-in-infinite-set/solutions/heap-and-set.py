import heapq


class SmallestInfiniteSet:
    def __init__(self):
        self.next_free = 1    # smallest number never taken out of the infinite set
        self.back = []        # numbers put back and not yet taken out, smallest on top
        self.in_back = set()  # the same numbers, for a quick duplicate check

    def pop_smallest(self):
        if self.back:
            num = heapq.heappop(self.back)
            self.in_back.discard(num)
            return num
        num = self.next_free
        self.next_free += 1
        return num

    def add_back(self, num):
        # Numbers from next_free up are still in the set, so only smaller ones can be put back.
        if num < self.next_free and num not in self.in_back:
            heapq.heappush(self.back, num)
            self.in_back.add(num)
