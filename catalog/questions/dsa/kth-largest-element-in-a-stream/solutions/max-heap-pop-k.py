import heapq


class KthLargest:
    def __init__(self, k, nums):
        self.k = k
        self.heap = list(nums)  # every value so far
        heapq.heapify_max(self.heap)  # a max-heap: heap[0] is the largest

    def add(self, val):
        heapq.heappush_max(self.heap, val)
        popped = [heapq.heappop_max(self.heap) for _ in range(self.k)]
        # Later calls still need the popped values, so they all go back.
        for item in popped:
            heapq.heappush_max(self.heap, item)
        return popped[-1]
