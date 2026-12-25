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
            pair = (x, y)
            total = degree[x] + degree[y]
            shared = 1 if pair in joined else 0
            rank = total - shared  # the shared road was counted at both ends
            best = max(best, rank)
    return best
