def missing_number(arr: list[int]) -> int:
    n = len(arr)
    first = arr[0]
    step = (arr[-1] - first) // n
    lo, hi = 0, n - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if arr[mid] == first + mid * step:
            lo = mid + 1
        else:
            hi = mid
    return first + lo * step
