def build_tree(parent: list[int]) -> TreeNode:
    n = len(parent)
    nodes = [TreeNode(i, None, None) for i in range(n)]
    root = 0
    for p in range(n):
        if parent[p] == -1:
            root = p
        kids = []
        for i in range(n):  # read the whole list to find who names p
            if parent[i] == p:
                kids.append(i)
        if len(kids) > 0:
            nodes[p].left = nodes[kids[0]]
        if len(kids) > 1:
            nodes[p].right = nodes[kids[1]]
    return nodes[root]
