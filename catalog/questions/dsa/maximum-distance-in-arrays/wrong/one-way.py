def max_distance(arrays):
    # Wrong on purpose: each new list is only measured from the smallest value so far up to its own largest.
    best = 0
    low = arrays[0][0]
    for arr in arrays[1:]:
        best = max(best, arr[-1] - low)
        low = min(low, arr[0])
    return best
