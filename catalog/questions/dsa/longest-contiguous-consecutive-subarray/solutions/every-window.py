def longest_consecutive_subarray(arr):
    best = 0
    n = len(arr)
    for i in range(n):
        for j in range(i, n):
            part = arr[i:j + 1]
            lo = min(part)
            hi = max(part)
            places = hi - lo + 1
            length = j - i + 1
            if places == length:
                best = max(best, length)
    return best
