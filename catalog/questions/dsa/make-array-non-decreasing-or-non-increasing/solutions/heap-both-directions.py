import heapq


def min_operations(nums: list[int]) -> int:
    costs = []
    for sign in (1, -1):  # 1: never going down, -1: never going up
        heap = []  # kept numbers; the one that could clash first is in front
        total = 0
        for x in nums:
            heapq.heappush(heap, (-sign * x, x))
            top = heap[0][1]  # largest kept number in the first pass, smallest in the second
            gap = sign * (top - x)
            if gap > 0:
                total += gap
                heapq.heapreplace(heap, (-sign * x, x))  # top leaves, x goes in a second time
        costs.append(total)
    return min(costs)
