def longest_consecutive_subarray(arr):
    # Wrong on purpose: gives up on a start as soon as one window from it has a value missing.
    best = 0
    n = len(arr)
    for i in range(n):
        lo = hi = arr[i]
        for j in range(i, n):
            lo = min(lo, arr[j])
            hi = max(hi, arr[j])
            if hi - lo != j - i:
                break
            best = max(best, j - i + 1)
    return best
