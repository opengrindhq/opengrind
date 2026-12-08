def missing_number(arr: list[int]) -> int:
    # Wrong on purpose: the span is divided by the number of gaps between the values seen, not by N.
    n = len(arr)
    first = arr[0]
    step = (arr[-1] - first) // (n - 1)
    lo, hi = 0, n - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if arr[mid] == first + mid * step:
            lo = mid + 1
        else:
            hi = mid
    return first + lo * step
