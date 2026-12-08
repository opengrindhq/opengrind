import heapq


class KthLargest:
    def __init__(self, k, nums):
        self.k = k
        self.top = []  # the k largest values so far; top[0] is the smallest of them
        for x in nums:
            self.add(x)

    def add(self, val):
        if len(self.top) < self.k:
            heapq.heappush(self.top, val)
        elif val > self.top[0]:
            heapq.heapreplace(self.top, val)
        return self.top[0]
