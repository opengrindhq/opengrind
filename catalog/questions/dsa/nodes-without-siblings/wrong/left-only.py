def nodes_without_siblings(root) -> list[int]:
    # Wrong on purpose: a lonely child is reported only when it is on the left.
    result = []
    stack = [] if root is None else [root]
    while stack:
        node = stack.pop()
        if node.left is not None and node.right is None:
            result.append(node.left.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return result
