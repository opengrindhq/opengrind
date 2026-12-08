import heapq


def min_operations(nums: list[int], k: int) -> int:
    # Wrong on purpose: keeps merging while the smallest number is at most k, not below k.
    heap = list(nums)
    heapq.heapify(heap)
    ops = 0
    while heap[0] <= k:
        x = heapq.heappop(heap)
        y = heapq.heappop(heap)
        heapq.heappush(heap, 2 * x + y)
        ops += 1
    return ops
