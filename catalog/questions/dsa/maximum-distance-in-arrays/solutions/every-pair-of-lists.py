def max_distance(arrays):
    best = 0
    m = len(arrays)
    for i in range(m):
        a = arrays[i]
        for j in range(i + 1, m):
            b = arrays[j]
            # Both lists are sorted, so the farthest pair is one list's last value and the other's first.
            one_way = abs(a[-1] - b[0])
            other_way = abs(b[-1] - a[0])
            best = max(best, one_way, other_way)
    return best
