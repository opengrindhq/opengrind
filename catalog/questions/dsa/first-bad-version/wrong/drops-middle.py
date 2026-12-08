def first_bad_version(n):
    # Wrong on purpose: a bad middle version is thrown away along with the upper half.
    lo, hi = 1, n
    while lo < hi:
        mid = (lo + hi) // 2
        if is_bad_version(mid):
            hi = mid - 1
        else:
            lo = mid + 1
    return lo
