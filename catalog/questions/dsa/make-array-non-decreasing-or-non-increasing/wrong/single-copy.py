import heapq


def _cost(nums: list[int], sign: int) -> int:
    heap: list[int] = []
    total = 0
    for x in nums:
        y = sign * x
        heapq.heappush(heap, -y)
        top = -heap[0]
        if top > y:
            total += top - y
            heapq.heappop(heap)  # Wrong on purpose: the lowered number is thrown away, not kept at y.
    return total


def min_operations(nums: list[int]) -> int:
    return min(_cost(nums, 1), _cost(nums, -1))
