import heapq


def min_time(blocks: list[int], split: int) -> int:
    heap = list(blocks)
    heapq.heapify(heap)
    while len(heap) > 1:
        a = heapq.heappop(heap)
        b = heapq.heappop(heap)
        heapq.heappush(heap, max(a, b) + split)
    return heap[0]
