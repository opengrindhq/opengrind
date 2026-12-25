def fits(arr, lo, hi, k):
    # Can the subarray arr[lo..hi] become strictly increasing by changing only position k?
    prev = None
    for p in range(lo, hi + 1):
        if p == k:
            continue
        if prev is not None and arr[p] <= prev:
            return False
        prev = arr[p]
    if lo < k < hi:
        # An integer must fit strictly between the two neighbours.
        gap = arr[k + 1] - arr[k - 1]
        if gap < 2:
            return False
    return True


def longest_after_one_change(arr: list[int]) -> int:
    n = len(arr)
    best = 1
    for lo in range(n):
        for hi in range(lo, n):
            if hi - lo + 1 <= best:
                continue
            if any(fits(arr, lo, hi, k) for k in range(lo, hi + 1)):
                best = hi - lo + 1
    return best
