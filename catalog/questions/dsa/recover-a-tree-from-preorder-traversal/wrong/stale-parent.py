def recover_from_preorder(traversal):
    # Wrong on purpose: keeps one level too many on the stack, so a sibling can become the parent.
    path = []
    root = None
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
        del path[depth + 1:]
        if not path:
            root = node
        elif path[-1].left is None:
            path[-1].left = node
        else:
            path[-1].right = node
        path.append(node)
    return root
