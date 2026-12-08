import heapq


class KthLargest:
    def __init__(self, k, nums):
        self.k = k
        self.heap = []  # a max-heap through negation
        for x in nums:
            self.push(x)

    def push(self, x):
        heapq.heappush(self.heap, -x)
        if len(self.heap) > self.k:
            heapq.heappop(self.heap)  # removes the largest value

    def add(self, val):
        self.push(val)
        return -self.heap[0]
