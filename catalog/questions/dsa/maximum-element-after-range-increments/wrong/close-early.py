def max_after_range_increments(n: int, operations: list[list[int]]) -> int:
    # Wrong on purpose: the minus 1 is placed at r instead of r + 1.
    diff = [0] * (n + 2)
    for l, r in operations:
        diff[l] += 1
        diff[r] -= 1
    best = 0
    cur = 0
    for i in range(1, n + 1):
        cur += diff[i]
        best = max(best, cur)
    return best
