import heapq


def total_cost(costs: list[int], k: int, candidates: int) -> int:
    # Wrong on purpose: the two groups are never checked for overlap, so one worker can be hired twice.
    n = len(costs)
    left = [(costs[i], i) for i in range(min(candidates, n))]
    right = [(costs[i], i) for i in range(max(0, n - candidates), n)]
    heapq.heapify(left)
    heapq.heapify(right)
    next_left = min(candidates, n)
    next_right = n - min(candidates, n)
    total = 0
    for session in range(k):
        side = right if right and (not left or right[0] < left[0]) else left
        cost, i = heapq.heappop(side)
        total += cost
        if side is left and next_left < n:
            heapq.heappush(left, (costs[next_left], next_left))
            next_left += 1
        if side is right and next_right > 0:
            next_right -= 1
            heapq.heappush(right, (costs[next_right], next_right))
    return total
