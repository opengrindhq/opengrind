import heapq


def min_sum_after_halving(nums: list[int], k: int) -> int:
    heap = [-x for x in nums]
    heapq.heapify(heap)
    for _ in range(k):
        largest = -heap[0]
        if largest == 0:
            break
        heapq.heapreplace(heap, -(largest // 2))
    return sum(-x for x in heap)
