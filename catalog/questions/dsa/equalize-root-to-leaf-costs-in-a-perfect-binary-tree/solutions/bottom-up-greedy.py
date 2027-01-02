def min_increments(n: int, cost: list[int]) -> int:
    # Node i is cost[i - 1]; work on a 1-indexed copy so the children of node i are 2 * i and 2 * i + 1.
    c = [0] + cost
    total = 0
    for i in range(n // 2, 0, -1):
        left, right = c[2 * i], c[2 * i + 1]
        gap = abs(left - right)
        total += gap
        # The cheaper child is raised by the gap, so both sides now cost what the dearer one does.
        c[i] += max(left, right)
    return total
