def find_kth_number(m, n, k):
    lo, hi = 1, m * n
    while lo < hi:
        mid = (lo + hi) // 2
        # Row i holds i, 2i, 3i, ...: min(n, mid // i) of its cells are at most mid.
        at_most = sum(min(n, mid // i) for i in range(1, m + 1))
        if at_most >= k:
            hi = mid
        else:
            lo = mid + 1
    return lo
