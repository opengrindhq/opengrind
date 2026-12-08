def valid_tree(n: int, edges: list[list[int]]) -> bool:
    # Wrong on purpose: the edge count alone decides, so a loop with a cut-off node passes.
    return len(edges) == n - 1
