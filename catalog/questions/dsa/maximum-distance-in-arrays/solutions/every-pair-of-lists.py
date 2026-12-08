def max_distance(arrays):
    best = 0
    for i in range(len(arrays)):
        for j in range(i + 1, len(arrays)):
            a, b = arrays[i], arrays[j]
            best = max(best, abs(a[-1] - b[0]), abs(b[-1] - a[0]))
    return best
