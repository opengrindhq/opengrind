def count_fence_ways(n, k):
    # Wrong on purpose: every post must differ from the one before it.
    return k * (k - 1) ** (n - 1)
