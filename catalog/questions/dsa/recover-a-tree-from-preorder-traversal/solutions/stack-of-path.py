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
        start = i
        while i < len(traversal) and traversal[i].isdigit():
            i += 1
        node = TreeNode(int(traversal[start:i]))
        # Cut the path back to this node's depth: its parent is then on top.
        del path[depth:]
        if not path:
            root = node
        elif path[-1].left is None:
            path[-1].left = node
        else:
            path[-1].right = node
        path.append(node)
    return root
