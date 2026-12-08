import heapq


def pick_gifts(gifts: list[int], k: int) -> int:
    # heapq is a min-heap, so the piles are stored negated to keep the biggest on top.
    heap = [-gift for gift in gifts]
    heapq.heapify(heap)
    for _ in range(k):
        top = -heap[0]
        heapq.heapreplace(heap, -int(top ** 0.5))
    return -sum(heap)
