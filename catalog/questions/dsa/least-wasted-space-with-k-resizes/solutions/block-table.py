def min_space_wasted_k_resizing(nums, k):
    n = len(nums)
    prefix = [0] * (n + 1)
    for i, v in enumerate(nums):
        prefix[i + 1] = prefix[i] + v
    # cost[s][e]: waste when the times s to e - 1 share one size, the largest need among them.
    cost = [[0] * (n + 1) for _ in range(n + 1)]
    for s in range(n):
        largest = 0
        for e in range(s + 1, n + 1):
            largest = max(largest, nums[e - 1])
            cost[s][e] = largest * (e - s) - (prefix[e] - prefix[s])
    INF = float("inf")
    # best[e]: least waste for the first e times, with one resize fewer than this row allows.
    best = [0] + [INF] * n
    for resizes in range(min(k + 1, n)):
        row = [0] * (n + 1)
        for e in range(1, n + 1):
            # The last stretch runs from time s to time e - 1. Try every start, and keep the best as cut.
            totals = [INF] * e
            cut = 0
            for s in range(e):
                if best[s] < INF:
                    totals[s] = best[s] + cost[s][e]
                if totals[s] < totals[cut]:
                    cut = s
            row[e] = totals[cut]
        best = row
    return best[n]
