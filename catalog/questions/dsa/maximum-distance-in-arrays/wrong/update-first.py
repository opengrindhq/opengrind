def max_distance(arrays):
    # Wrong on purpose: the lowest and highest values are updated before measuring, so a list is paired with itself.
    best = 0
    low = arrays[0][0]
    high = arrays[0][-1]
    for arr in arrays[1:]:
        low = min(low, arr[0])
        high = max(high, arr[-1])
        best = max(best, arr[-1] - low, high - arr[0])
    return best
