def maximal_network_rank(n, roads):
    # Wrong on purpose: a road between the two cities is counted once for each of them.
    degree = [0] * n
    for a, b in roads:
        degree[a] += 1
        degree[b] += 1
    return max(degree[x] + degree[y] for x in range(n) for y in range(x + 1, n))
