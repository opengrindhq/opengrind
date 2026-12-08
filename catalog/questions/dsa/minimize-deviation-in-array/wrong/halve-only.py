import heapq


def minimum_deviation(nums):
    # Wrong on purpose: never doubles an odd value, so it stops at the first odd largest value.
    heap = [-x for x in nums]
    heapq.heapify(heap)
    low = min(nums)
    best = -heap[0] - low
    while True:
        top = -heapq.heappop(heap)
        if top % 2:
            break
        top //= 2
        heapq.heappush(heap, -top)
        low = min(low, top)
        best = min(best, -heap[0] - low)
    return best
