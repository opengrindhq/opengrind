def mst_weight(n: int, edges: list[list[int]]) -> int:
    by_weight = sorted(edges, key=lambda edge: edge[2])
    total = 0
    for u, v, w in by_weight[: n - 1]:
        total += w
    return total
