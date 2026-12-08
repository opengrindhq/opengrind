def nodes_without_siblings(root) -> list[int]:
    result = []
    stack = [] if root is None else [root]
    while stack:
        node = stack.pop()
        if node.left is not None and node.right is None:
            result.append(node.left.val)
        if node.right is not None and node.left is None:
            result.append(node.right.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return result
