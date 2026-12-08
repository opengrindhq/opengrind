def find_closest_elements(arr: list[int], k: int, x: int) -> list[int]:
    # The answer is k neighbours in a row, so search over where that run starts.
    lo, hi = 0, len(arr) - k
    while lo < hi:
        mid = (lo + hi) // 2
        if abs(x - arr[mid]) > abs(arr[mid + k] - x):
            lo = mid + 1
        else:
            hi = mid
    return arr[lo:lo + k]
