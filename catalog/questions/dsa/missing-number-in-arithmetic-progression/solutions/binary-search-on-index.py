def missing_number(arr: list[int]) -> int:
    n = len(arr)
    first = arr[0]
    step = (arr[-1] - first) // n  # n values seen plus one missing: n steps from first to last
    lo, hi = 0, n - 1
    while lo < hi:
        mid = (lo + hi) // 2
        value = arr[mid]
        expected = first + mid * step
        if value == expected:
            lo = mid + 1  # nothing is missing up to mid
        else:
            hi = mid  # the gap is before mid, and mid may be the first value after it
    return first + lo * step
