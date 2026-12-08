def max_distance(arrays):
    # Wrong on purpose: takes the largest and smallest values overall, even when both come from one list.
    return max(a[-1] for a in arrays) - min(a[0] for a in arrays)
