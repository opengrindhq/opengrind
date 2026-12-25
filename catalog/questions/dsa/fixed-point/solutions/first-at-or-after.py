def fixed_point(arr: list[int]) -> int:
    lo, hi = 0, len(arr)
    while lo < hi:
        mid = (lo + hi) // 2
        value = arr[mid]
        # The gap never falls from left to right, so its sign says which side to drop.
        gap = value - mid
        if gap >= 0:
            hi = mid
        else:
            lo = mid + 1
    # lo is the first position whose gap isn't negative, if there is one. It matches only if the gap is 0.
    return lo if lo < len(arr) and arr[lo] == lo else -1
