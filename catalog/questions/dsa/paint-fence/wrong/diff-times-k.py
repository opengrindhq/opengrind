def count_fence_ways(n, k):
    # Wrong on purpose: a differing post is counted in k ways, which includes repeating the colour before.
    if n == 1:
        return k
    same, diff = k, k * (k - 1)
    for _ in range(n - 2):
        same, diff = diff, (same + diff) * k
    return same + diff
