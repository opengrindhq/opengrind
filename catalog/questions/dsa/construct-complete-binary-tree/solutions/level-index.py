def construct_complete_tree(values: list[int]):
    n = len(values)
    nodes = [TreeNode(v, None, None) for v in values]
    for i in range(n):
        left = 2 * i + 1  # position i's children, when those positions exist
        right = 2 * i + 2
        if left < n:
            nodes[i].left = nodes[left]
        if right < n:
            nodes[i].right = nodes[right]
    return nodes[0]
