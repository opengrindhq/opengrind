def find_closest_elements(arr: list[int], k: int, x: int) -> list[int]:
    # The answer is k neighbours in a row, so search over where that block starts.
    lo, hi = 0, len(arr) - k
    while lo < hi:
        mid = (lo + hi) // 2
        first = arr[mid]
        after = arr[mid + k]
        first_gap = abs(x - first)
        after_gap = abs(after - x)
        if first_gap > after_gap:
            lo = mid + 1
        else:
            hi = mid
    return arr[lo:lo + k]
