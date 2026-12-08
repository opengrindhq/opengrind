def remove_order(parent: list[int], rebellious: list[int]) -> list[int]:
    # Wrong on purpose: only leaves are treated as removable, so a rebellious node with rebellious children is skipped.
    n = len(parent)
    has_child = [False] * n
    for v in range(1, n):
        has_child[parent[v]] = True
    return [v for v in range(1, n) if rebellious[v] == 1 and not has_child[v]]
