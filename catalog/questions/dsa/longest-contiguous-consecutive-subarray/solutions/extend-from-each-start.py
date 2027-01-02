def longest_consecutive_subarray(arr):
    best = 0
    n = len(arr)
    for i in range(n):
        lo = hi = arr[i]
        for j in range(i, n):
            value = arr[j]
            lo = min(lo, value)
            hi = max(hi, value)
            places = hi - lo + 1
            length = j - i + 1
            if places == length:
                best = max(best, length)
    return best
