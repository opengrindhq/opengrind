import heapq


def min_operations(nums: list[int], k: int) -> int:
    heap = list(nums)
    heapq.heapify(heap)
    ops = 0
    while heap[0] < k:
        x = heapq.heappop(heap)
        y = heapq.heappop(heap)
        merged = 2 * x + y
        heapq.heappush(heap, merged)
        ops += 1
    return ops
