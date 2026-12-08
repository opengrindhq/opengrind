def connected_queries(positions: list[int], threshold: int, queries: list[list[int]]) -> list[bool]:
    n = len(positions)
    order = sorted(range(n), key=lambda i: positions[i])
    group = [0] * n
    for k in range(1, n):
        gap = positions[order[k]] - positions[order[k - 1]]
        group[order[k]] = group[order[k - 1]] + (1 if gap > threshold else 0)
    return [group[a] == group[b] for a, b in queries]
