def peak_index_in_mountain_array(arr: list[int]) -> int:
    # Wrong on purpose: when the middle is falling, it throws away the middle itself, which may be the peak.
    lo, hi = 0, len(arr) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if arr[mid] < arr[mid + 1]:
            lo = mid + 1
        else:
            hi = mid - 1
    return lo
