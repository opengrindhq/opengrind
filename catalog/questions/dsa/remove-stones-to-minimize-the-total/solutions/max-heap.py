import heapq


def min_stone_sum(piles: list[int], k: int) -> int:
    # heapq is a min-heap, so the piles are stored negated to keep the largest on top.
    heap = [-p for p in piles]
    heapq.heapify(heap)
    for _ in range(k):
        top = -heap[0]
        heapq.heapreplace(heap, -(top - top // 2))
    return -sum(heap)
