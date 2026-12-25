def min_search_cost(keys: list[int], freq: list[int]) -> int:
    n = len(keys)
    prefix = [0] * (n + 1)
    for k in range(n):
        prefix[k + 1] = prefix[k] + freq[k]
    # cost[i][j] is the cheapest tree for the keys at i .. j-1. A run with no keys costs 0.
    cost = [[0] * (n + 1) for _ in range(n + 1)]
    for length in range(1, n + 1):
        for i in range(n - length + 1):
            j = i + length
            weight = prefix[j] - prefix[i]
            cheapest = float("inf")
            for r in range(i, j):
                # The key at r goes on top. Both sides are shorter runs, already solved.
                left = cost[i][r]
                right = cost[r + 1][j]
                total = weight + left + right
                cheapest = min(cheapest, total)
            cost[i][j] = cheapest
    return cost[0][n]
