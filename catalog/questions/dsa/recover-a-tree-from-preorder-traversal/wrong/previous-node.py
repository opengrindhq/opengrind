def recover_from_preorder(traversal):
    # Wrong on purpose: every node is taken to be a child of the node written just before it.
    root = None
    prev = None
    i = 0
    while i < len(traversal):
        while traversal[i] == "-":
            i += 1
        start = i
        while i < len(traversal) and traversal[i].isdigit():
            i += 1
        node = TreeNode(int(traversal[start:i]))
        if prev is None:
            root = node
        elif prev.left is None:
            prev.left = node
        else:
            prev.right = node
        prev = node
    return root
