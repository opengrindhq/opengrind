def recover_from_preorder(traversal: str) -> TreeNode:
    root = None
    # path[d] is the latest node written at depth d.
    path: list[TreeNode] = []
    i = 0
    while i < len(traversal):
        depth = 0
        while traversal[i] == "-":
            depth += 1
            i += 1
        value = 0
        while i < len(traversal) and traversal[i].isdigit():
            value = value * 10 + int(traversal[i])
            i += 1
        node = TreeNode(value)
        # Cut the path back to this node's depth: its parent is then last.
        while len(path) > depth:
            path.pop()
        if not path:
            root = node
        else:
            parent = path[-1]
            if parent.left is None:
                parent.left = node
            else:
                parent.right = node
        path.append(node)
    return root
