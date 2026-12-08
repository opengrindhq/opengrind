import heapq


def minimum_deviation(nums):
    # Double every odd value once. From here on, values can only go down.
    heap = []
    low = None
    for x in nums:
        v = x * 2 if x % 2 else x
        heap.append(-v)
        if low is None or v < low:
            low = v
    heapq.heapify(heap)
    best = -heap[0] - low
    while True:
        top = -heapq.heappop(heap)
        best = min(best, top - low)
        if top % 2:
            break
        top //= 2
        heapq.heappush(heap, -top)
        low = min(low, top)
    return best
