def max_probability(n: int, edges: list[list[int]], succ_prob: list[float], start_node: int, end_node: int) -> float:
    best = [0.0] * n
    best[start_node] = 1.0
    changed = True
    while changed:
        changed = False
        for (a, b), p in zip(edges, succ_prob):
            if best[a] * p > best[b]:
                best[b] = best[a] * p
                changed = True
            if best[b] * p > best[a]:
                best[a] = best[b] * p
                changed = True
    return best[end_node]
