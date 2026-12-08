def longest_consecutive_subarray(arr):
    best = 0
    n = len(arr)
    for i in range(n):
        for j in range(i, n):
            part = arr[i:j + 1]
            if max(part) - min(part) == len(part) - 1:
                best = max(best, len(part))
    return best
