def max_distance(arrays):
    best = 0
    low = arrays[0][0]
    high = arrays[0][-1]
    for i in range(1, len(arrays)):
        # Each list is sorted, so its first value is its smallest and its last value is its largest.
        first = arrays[i][0]
        last = arrays[i][-1]
        up = last - low
        down = high - first
        best = max(best, up, down)
        # Update only after measuring, so this list is never paired with itself.
        low = min(low, first)
        high = max(high, last)
    return best
