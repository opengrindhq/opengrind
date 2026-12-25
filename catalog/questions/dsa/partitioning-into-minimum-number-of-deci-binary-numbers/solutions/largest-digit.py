def min_partitions(n):
    best = 0
    for c in n:
        digit = int(c)
        best = max(best, digit)
    return best
