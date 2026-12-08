import heapq


def min_operations(nums: list[int]) -> int:
    # Wrong on purpose: only the non-decreasing direction is checked.
    heap: list[int] = []
    total = 0
    for x in nums:
        heapq.heappush(heap, -x)
        top = -heap[0]
        if top > x:
            total += top - x
            heapq.heapreplace(heap, -x)
    return total
