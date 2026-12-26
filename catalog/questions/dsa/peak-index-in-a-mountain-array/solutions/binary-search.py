def peak_index_in_mountain_array(arr: list[int]) -> int:
    lo, hi = 0, len(arr) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        value, after = arr[mid], arr[mid + 1]
        if value < after:
            lo = mid + 1  # still climbing: the peak is after mid
        else:
            hi = mid  # falling: mid may be the peak, so keep it
    return lo
