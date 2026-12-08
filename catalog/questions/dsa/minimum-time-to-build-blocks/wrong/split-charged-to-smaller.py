import heapq


def min_time(blocks: list[int], split: int) -> int:
    # Wrong on purpose: the split cost is added to the smaller of the two finished jobs.
    heap = list(blocks)
    heapq.heapify(heap)
    while len(heap) > 1:
        a = heapq.heappop(heap)
        b = heapq.heappop(heap)
        heapq.heappush(heap, max(a + split, b))
    return heap[0]
