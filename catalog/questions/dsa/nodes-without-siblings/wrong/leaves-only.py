def nodes_without_siblings(root) -> list[int]:
    # Wrong on purpose: only a lonely child that is also a leaf is reported.
    result = []
    stack = [] if root is None else [root]
    while stack:
        node = stack.pop()
        for child, other in ((node.left, node.right), (node.right, node.left)):
            if child is not None and other is None and child.left is None and child.right is None:
                result.append(child.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    return result
