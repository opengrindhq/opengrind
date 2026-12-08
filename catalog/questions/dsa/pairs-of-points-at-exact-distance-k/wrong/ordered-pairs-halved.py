def count_pairs(coordinates, k):
    # Wrong on purpose: counts ordered pairs against a full map, then halves. A point also matches itself when k is 0.
    counts = {}
    for x, y in coordinates:
        key = (x << 20) | y
        counts[key] = counts.get(key, 0) + 1
    total = 0
    for x, y in coordinates:
        for a in range(k + 1):
            total += counts.get(((x ^ a) << 20) | (y ^ (k - a)), 0)
    return total // 2
