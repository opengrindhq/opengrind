import heapq


def last_stone_weight(stones: list[int]) -> int:
    # Python's heap is a min-heap, so the weights are stored negated.
    heap = [-s for s in stones]
    heapq.heapify(heap)
    while len(heap) > 1:
        heavier = -heapq.heappop(heap)
        lighter = -heapq.heappop(heap)
        if heavier != lighter:
            heapq.heappush(heap, -(heavier - lighter))
    return -heap[0] if heap else 0
