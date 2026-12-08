def maximize_sum_of_weights(edges: list[list[int]], k: int) -> int:
    # Wrong on purpose: take the heaviest edges first and keep an edge whenever both ends still have room.
    degree = [0] * (len(edges) + 1)
    total = 0
    for u, v, w in sorted(edges, key=lambda e: -e[2]):
        if degree[u] < k and degree[v] < k:
            degree[u] += 1
            degree[v] += 1
            total += w
    return total
