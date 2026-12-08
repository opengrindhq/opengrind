def longest_consecutive_subarray(arr):
    best = 0
    n = len(arr)
    for i in range(n):
        lo = hi = arr[i]
        for j in range(i, n):
            lo = min(lo, arr[j])
            hi = max(hi, arr[j])
            if hi - lo == j - i:
                best = max(best, j - i + 1)
    return best
