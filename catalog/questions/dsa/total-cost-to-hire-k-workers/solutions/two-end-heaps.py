import heapq


def total_cost(costs: list[int], k: int, candidates: int) -> int:
    n = len(costs)
    left, right = [], []  # heaps of (cost, position) for the candidates at each end
    lo, hi = 0, n - 1  # workers from lo to hi are not yet in either group
    while len(left) < candidates and lo <= hi:
        heapq.heappush(left, (costs[lo], lo))
        lo += 1
    while len(right) < candidates and lo <= hi:
        heapq.heappush(right, (costs[hi], hi))
        hi -= 1
    total = 0
    for session in range(k):
        from_right = bool(right) and (not left or right[0] < left[0])
        # Refill only the end that was used, from the workers not yet in a group.
        if from_right:
            cost, i = heapq.heappop(right)
            if lo <= hi:
                heapq.heappush(right, (costs[hi], hi))
                hi -= 1
        else:
            cost, i = heapq.heappop(left)
            if lo <= hi:
                heapq.heappush(left, (costs[lo], lo))
                lo += 1
        total += cost
    return total
