def maximal_network_rank(n, roads):
    # Wrong on purpose: only the two busiest cities are compared, as if they were always the best pair.
    degree = [0] * n
    joined = set()
    for a, b in roads:
        degree[a] += 1
        degree[b] += 1
        joined.add((min(a, b), max(a, b)))
    x, y = sorted(range(n), key=lambda c: -degree[c])[:2]
    rank = degree[x] + degree[y]
    if (min(x, y), max(x, y)) in joined:
        rank -= 1
    return rank
