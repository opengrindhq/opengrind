def max_length(arr):
    best = 0
    n = len(arr)
    for mask in range(1 << n):
        joined = "".join(arr[i] for i in range(n) if mask >> i & 1)
        if len(set(joined)) == len(joined):
            best = max(best, len(joined))
    return best
