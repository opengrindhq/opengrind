def max_distance(arrays):
    best = 0
    low = arrays[0][0]
    high = arrays[0][-1]
    for arr in arrays[1:]:
        # Each list is sorted, so its first value is its smallest and its last value is its largest.
        best = max(best, arr[-1] - low, high - arr[0])
        low = min(low, arr[0])
        high = max(high, arr[-1])
    return best
