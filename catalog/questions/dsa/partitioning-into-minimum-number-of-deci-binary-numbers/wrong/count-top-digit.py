def min_partitions(n):
    # Wrong on purpose: counts the places that hold the largest digit.
    top = max(n)
    return n.count(top)
