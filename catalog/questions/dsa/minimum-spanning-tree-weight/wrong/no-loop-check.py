def mst_weight(n: int, edges: list[list[int]]) -> int:
    weights = sorted(e[2] for e in edges)
    return sum(weights[: n - 1])
