import heapq


def min_time(blocks: list[int], split: int) -> int:
    heap = list(blocks)
    heapq.heapify(heap)
    while len(heap) > 1:
        a = heapq.heappop(heap)
        b = heapq.heappop(heap)
        joined = max(a, b) + split  # one split, then the slower of the two
        heapq.heappush(heap, joined)
    return heap[0]
