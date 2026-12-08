def find_kth_positive(arr: list[int], k: int) -> int:
    lo, hi = 0, len(arr)
    while lo < hi:
        mid = (lo + hi) // 2
        # Missing numbers below arr[mid]: its value, minus the positions at or below it.
        if arr[mid] - (mid + 1) < k:
            lo = mid + 1
        else:
            hi = mid
    # The lo entries before the answer are all listed, so the answer sits k numbers past them.
    return k + lo
