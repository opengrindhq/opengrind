import heapq


def last_stone_weight(stones: list[int]) -> int:
    heap = list(stones)
    heapq.heapify_max(heap)  # a max-heap: heap[0] is always the heaviest stone
    while len(heap) > 1:
        heavier = heapq.heappop_max(heap)
        lighter = heapq.heappop_max(heap)
        leftover = heavier - lighter
        if leftover > 0:
            heapq.heappush_max(heap, leftover)
    return heap[0] if heap else 0
