def max_sum_with_length_bounds(profit: list[int], low: int, high: int) -> int:
    # Wrong on purpose: the lower limit is ignored, so runs of any length up to high count.
    n = len(profit)
    prefix = [0] * (n + 1)
    for k in range(n):
        prefix[k + 1] = prefix[k] + profit[k]
    best = None
    for j in range(1, n + 1):
        for i in range(max(0, j - high), j):
            total = prefix[j] - prefix[i]
            if best is None or total > best:
                best = total
    return best
