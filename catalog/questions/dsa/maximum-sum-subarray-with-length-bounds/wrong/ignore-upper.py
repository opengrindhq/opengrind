def max_sum_with_length_bounds(profit: list[int], low: int, high: int) -> int:
    # Wrong on purpose: the upper limit is ignored, so any run of at least low days counts.
    n = len(profit)
    prefix = [0] * (n + 1)
    for k in range(n):
        prefix[k + 1] = prefix[k] + profit[k]
    best = None
    for i in range(n + 1):
        for j in range(i + low, n + 1):
            total = prefix[j] - prefix[i]
            if best is None or total > best:
                best = total
                days = j - i  # the length of the best run, never compared with high
    return best
