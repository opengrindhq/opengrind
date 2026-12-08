def del_nodes(root, to_delete):
    delete = set(to_delete)
    # Record each node's parent first, without changing the tree.
    parent = {}
    nodes = []
    stack = [(root, None)] if root is not None else []
    while stack:
        node, par = stack.pop()
        nodes.append(node)
        parent[node] = par
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, node))

    def copy(node):
        # A fresh copy of the surviving part under node; a deleted node ends the copy.
        if node is None or node.val in delete:
            return None
        return TreeNode(node.val, copy(node.left), copy(node.right))

    forest = []
    for node in nodes:
        if node.val in delete:
            continue
        par = parent[node]
        if par is None or par.val in delete:
            forest.append(copy(node))
    return forest
