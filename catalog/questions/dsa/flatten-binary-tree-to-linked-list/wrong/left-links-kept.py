def flatten(root: TreeNode) -> None:
    # Wrong on purpose: the right pointers follow pre-order, but the left pointers are never cleared.
    nodes = []
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        nodes.append(node)
        if node.right is not None:
            stack.append(node.right)
        if node.left is not None:
            stack.append(node.left)
    for current, following in zip(nodes, nodes[1:]):
        current.right = following
