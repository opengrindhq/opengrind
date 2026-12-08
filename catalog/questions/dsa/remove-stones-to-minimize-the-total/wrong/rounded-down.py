import heapq


def min_stone_sum(piles: list[int], k: int) -> int:
    # Wrong on purpose: keeps floor of half the pile, so it removes the rounded-up half instead.
    heap = [-p for p in piles]
    heapq.heapify(heap)
    for _ in range(k):
        top = -heap[0]
        heapq.heapreplace(heap, -(top // 2))
    return -sum(heap)
