def min_increments(n: int, cost: list[int]) -> int:
    # Node i is cost[i - 1]; work on a 1-indexed copy so the children of node i are 2 * i and 2 * i + 1.
    c = [0] + cost
    total = 0
    for i in range(n // 2, 0, -1):
        left, right = c[2 * i], c[2 * i + 1]
        total += abs(left - right)
        # The cheaper child was raised to match, so the node now carries the dearer child's cost.
        c[i] += max(left, right)
    return total
