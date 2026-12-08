def construct_complete_tree(values: list[int]):
    n = len(values)
    nodes = [TreeNode(v, None, None) for v in values]
    # Slot i's children sit at 2 * i + 1 and 2 * i + 2 when those slots exist.
    for i in range(n):
        if 2 * i + 1 < n:
            nodes[i].left = nodes[2 * i + 1]
        if 2 * i + 2 < n:
            nodes[i].right = nodes[2 * i + 2]
    return nodes[0]
