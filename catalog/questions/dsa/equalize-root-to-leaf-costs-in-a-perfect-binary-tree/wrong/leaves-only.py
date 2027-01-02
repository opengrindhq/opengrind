def min_increments(n: int, cost: list[int]) -> int:
    # Wrong on purpose: pays for every short path at its leaf, where a raise lifts only that one path.
    path = [0] * (n + 1)
    for i in range(1, n + 1):
        path[i] = path[i // 2] + cost[i - 1]
    dearest = max(path)
    total = 0
    for leaf in range(n // 2 + 1, n + 1):
        short = dearest - path[leaf]
        total += short
    return total
