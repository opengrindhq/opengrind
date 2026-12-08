import heapq


def min_time(blocks: list[int], split: int) -> int:
    # Wrong on purpose: a split is treated as free when two jobs are combined.
    heap = list(blocks)
    heapq.heapify(heap)
    while len(heap) > 1:
        a = heapq.heappop(heap)
        b = heapq.heappop(heap)
        heapq.heappush(heap, max(a, b))
    return heap[0]
