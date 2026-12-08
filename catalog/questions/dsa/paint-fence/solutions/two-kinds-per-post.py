def count_fence_ways(n, k):
    if n == 1:
        return k
    # same: fences whose last two posts match. diff: fences whose last two posts differ.
    same, diff = k, k * (k - 1)
    for _ in range(n - 2):
        same, diff = diff, (same + diff) * (k - 1)
    return same + diff
