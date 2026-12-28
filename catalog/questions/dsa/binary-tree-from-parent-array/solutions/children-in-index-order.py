def build_tree(parent: list[int]) -> TreeNode:
    n = len(parent)
    nodes = [TreeNode(i, None, None) for i in range(n)]
    kids = [[] for _ in range(n)]
    root = 0
    for i in range(n):
        if parent[i] == -1:
            root = i
        else:
            kids[parent[i]].append(i)
    # Labels are scanned in order, so each kids list is already sorted.
    for p in range(n):
        if len(kids[p]) > 0:
            nodes[p].left = nodes[kids[p][0]]
        if len(kids[p]) > 1:
            nodes[p].right = nodes[kids[p][1]]
    return nodes[root]
