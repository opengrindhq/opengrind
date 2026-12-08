def first_bad_version(n):
    # Wrong on purpose: returns the first bad version the search happens to check.
    lo, hi = 1, n
    while lo < hi:
        mid = lo + (hi - lo) // 2
        if is_bad_version(mid):
            return mid
        lo = mid + 1
    return lo
