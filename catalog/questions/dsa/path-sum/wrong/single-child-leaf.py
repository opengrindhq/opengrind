def has_path_sum(root, target_sum: int) -> bool:
    # Wrong on purpose: a node missing one child is taken for a leaf.
    if root is None:
        return False
    stack = [(root, target_sum - root.val)]
    while stack:
        node, leftover = stack.pop()
        if node.left is None or node.right is None:
            if leftover == 0:
                return True
        if node.left is not None:
            stack.append((node.left, leftover - node.left.val))
        if node.right is not None:
            stack.append((node.right, leftover - node.right.val))
    return False
