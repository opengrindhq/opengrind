def missing_number(arr: list[int]) -> int:
    # Wrong on purpose: the step is read from the first two values, which may straddle the gap.
    n = len(arr)
    first = arr[0]
    step = arr[1] - arr[0]
    lo, hi = 0, n - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if arr[mid] == first + mid * step:
            lo = mid + 1
        else:
            hi = mid
    return first + lo * step
