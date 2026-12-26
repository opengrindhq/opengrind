def max_sum_with_length_bounds(profit: list[int], low: int, high: int) -> int:
    n = len(profit)
    prefix = [0] * (n + 1)  # prefix[k]: the total of the first k days
    for k in range(n):
        prefix[k + 1] = prefix[k] + profit[k]
    best = None
    for j in range(low, n + 1):
        oldest = max(0, j - high)
        for i in range(oldest, j - low + 1):
            total = prefix[j] - prefix[i]
            if best is None or total > best:
                best = total
    return best
