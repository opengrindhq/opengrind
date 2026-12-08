def min_increments(n: int, cost: list[int]) -> int:
    # Wrong on purpose: compares the raw costs of sibling nodes and never carries a subtree's cost up.
    total = 0
    for i in range(n // 2, 0, -1):
        total += abs(cost[2 * i - 1] - cost[2 * i])
    return total
