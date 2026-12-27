def max_after_range_increments(n: int, operations: list[list[int]]) -> int:
    diff = [0] * (n + 2)
    for l, r in operations:
        past = r + 1
        diff[l] += 1
        diff[past] -= 1
    best = 0
    total = 0
    for i in range(1, n + 1):
        total += diff[i]
        best = max(best, total)
    return best
