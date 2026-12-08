def min_search_cost(keys: list[int], freq: list[int]) -> int:
    n = len(keys)
    prefix = [0] * (n + 1)
    for i in range(n):
        prefix[i + 1] = prefix[i] + freq[i]
    # cost[i][j] is the best cost for keys i .. j-1; an empty range costs 0.
    cost = [[0] * (n + 1) for _ in range(n + 1)]
    for length in range(1, n + 1):
        for i in range(0, n - length + 1):
            j = i + length
            best = min(cost[i][r] + cost[r + 1][j] for r in range(i, j))
            cost[i][j] = best + prefix[j] - prefix[i]
    return cost[0][n]
