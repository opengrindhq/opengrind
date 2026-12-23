def min_frog_cost(heights: list[int], k: int) -> int:
    n = len(heights)
    # cost[i] is the least total cost to reach stair i.
    cost = [0] * n
    for i in range(1, n):
        best = float("inf")
        # The last jump onto stair i came from one of the up to k stairs before it.
        for j in range(max(0, i - k), i):
            jump = abs(heights[i] - heights[j])
            total = cost[j] + jump
            best = min(best, total)
        cost[i] = best
    return cost[n - 1]
