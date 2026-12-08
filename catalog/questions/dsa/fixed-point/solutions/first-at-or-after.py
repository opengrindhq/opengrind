def fixed_point(arr: list[int]) -> int:
    lo, hi = 0, len(arr)
    while lo < hi:
        mid = (lo + hi) // 2
        # Value minus position never decreases, so the first non-negative gap is the only place a match can start.
        if arr[mid] >= mid:
            hi = mid
        else:
            lo = mid + 1
    return lo if lo < len(arr) and arr[lo] == lo else -1
