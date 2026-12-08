def find_min_height_trees(n: int, edges: list[list[int]]) -> list[int]:
    # Wrong on purpose: treats the node with the most links as the centre of the tree.
    degree = [0] * n
    for a, b in edges:
        degree[a] += 1
        degree[b] += 1
    most = max(degree)
    return [v for v in range(n) if degree[v] == most]
