def peak(arr):
    lo, hi = 0, arr.length() - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if arr.get(mid) < arr.get(mid + 1):
            lo = mid + 1
        else:
            hi = mid
    return lo
