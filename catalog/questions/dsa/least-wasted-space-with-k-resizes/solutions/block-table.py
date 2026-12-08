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
    INF = 10 ** 18
    # best[e]: least waste for the first e times with the blocks used so far.
    best = [0] + [INF] * n
    for _ in range(min(k + 1, n)):
        best = [best[0]] + [
            min(best[e], min(best[s] + cost[s][e] for s in range(e))) for e in range(1, n + 1)
        ]
    return best[n]
