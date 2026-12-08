def max_probability(n: int, edges: list[list[int]], succ_prob: list[float], start_node: int, end_node: int) -> float:
    # Wrong on purpose: relaxes each link once, in the order given, and never goes back over the list.
    best = [0.0] * n
    best[start_node] = 1.0
    for (a, b), p in zip(edges, succ_prob):
        best[b] = max(best[b], best[a] * p)
        best[a] = max(best[a], best[b] * p)
    return best[end_node]
