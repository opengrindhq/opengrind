import heapq


def total_cost(costs: list[int], k: int, candidates: int) -> int:
    # Wrong on purpose: the two groups are built once and never refilled after a hire.
    n = len(costs)
    left = [(costs[i], i) for i in range(min(candidates, n))]
    right = [(costs[i], i) for i in range(max(0, n - candidates), n)]
    heapq.heapify(left)
    heapq.heapify(right)
    total = 0
    for _ in range(k):
        options = []
        if left:
            options.append((left[0], left))
        if right:
            options.append((right[0], right))
        if not options:
            break
        best, side = min(options, key=lambda option: option[0])
        heapq.heappop(side)
        total += best[0]
    return total
