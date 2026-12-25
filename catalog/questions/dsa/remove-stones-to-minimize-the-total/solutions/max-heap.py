import heapq


def min_stone_sum(piles: list[int], k: int) -> int:
    # heapq keeps the smallest item in front, so each pile goes in as (-size, size): the largest pile is in front.
    heap = [(-size, size) for size in piles]
    heapq.heapify(heap)
    for op in range(k):
        size = heap[0][1]
        removed = size // 2
        kept = size - removed  # an odd pile keeps the larger part
        heapq.heapreplace(heap, (-kept, kept))  # take the front out and put the kept size in
    return sum(size for _, size in heap)
