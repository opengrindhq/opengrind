def del_nodes(root, to_delete):
    deleted = set(to_delete)
    # Record each node's parent first, without changing the tree.
    parent = {}
    nodes = []
    stack = [(root, None)] if root is not None else []
    while stack:
        node, above = stack.pop()
        nodes.append(node)
        parent[node] = above
        for child in (node.left, node.right):
            if child is not None:
                stack.append((child, node))

    def copy(node):
        # A fresh copy of the surviving part under node; a deleted node ends the copy.
        if node is None or node.val in deleted:
            return None
        return TreeNode(node.val, copy(node.left), copy(node.right))

    forest = []
    for node in nodes:
        gone = node.val in deleted
        above = parent[node]
        # A survivor with no surviving parent is the top of a tree of its own.
        top = not gone and (above is None or above.val in deleted)
        if top:
            forest.append(copy(node))
    return forest
