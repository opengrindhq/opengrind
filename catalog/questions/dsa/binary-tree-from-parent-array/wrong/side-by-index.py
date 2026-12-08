def build_tree(parent: list[int]) -> TreeNode:
    # Wrong on purpose: the side is picked by comparing the child's label with its parent's label.
    n = len(parent)
    nodes = [TreeNode(i, None, None) for i in range(n)]
    root = 0
    for i, p in enumerate(parent):
        if p == -1:
            root = i
        elif i < p:
            nodes[p].left = nodes[i]
        else:
            nodes[p].right = nodes[i]
    return nodes[root]
