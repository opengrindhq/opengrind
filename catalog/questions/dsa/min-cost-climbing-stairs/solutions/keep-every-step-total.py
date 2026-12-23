def min_cost_climbing_stairs(cost: list[int]) -> int:
    n = len(cost)
    # best[i] is the least paid to stand on step i, before its own fee. Steps 0 and 1 are free starts.
    best = [0] * (n + 1)
    for i in range(2, n + 1):
        one_down = i - 1
        two_down = i - 2
        from_one = best[one_down] + cost[one_down]
        from_two = best[two_down] + cost[two_down]
        best[i] = min(from_one, from_two)
    return best[n]
