def maximal_network_rank(n, roads):
    degree = [0] * n
    joined = set()
    for a, b in roads:
        degree[a] += 1
        degree[b] += 1
        joined.add((min(a, b), max(a, b)))
    best = 0
    for x in range(n):
        for y in range(x + 1, n):
            rank = degree[x] + degree[y]
            if (x, y) in joined:
                rank -= 1  # the shared road is counted once
            best = max(best, rank)
    return best
