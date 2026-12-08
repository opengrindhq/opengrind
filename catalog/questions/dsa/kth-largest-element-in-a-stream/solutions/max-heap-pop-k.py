import heapq


class KthLargest:
    def __init__(self, k, nums):
        self.k = k
        self.heap = [-x for x in nums]  # negated: heapq is a min-heap
        heapq.heapify(self.heap)

    def add(self, val):
        heapq.heappush(self.heap, -val)
        popped = [heapq.heappop(self.heap) for _ in range(self.k)]
        for item in popped:
            heapq.heappush(self.heap, item)
        return -popped[-1]
