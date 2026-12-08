def fixed_point(arr: list[int]) -> int:
    lo, hi = 0, len(arr) - 1
    while lo <= hi:
        mid = (lo + hi) // 2
        if arr[mid] == mid:
            return mid
        if arr[mid] < mid:
            lo = mid + 1
        else:
            hi = mid - 1
    return -1
