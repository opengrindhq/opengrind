def sum_of_left_leaves(root: TreeNode) -> int:
    if root is None:
        return 0
    total = 0
    # Each entry pairs a node with whether it is the left child of its parent. The root has no parent.
    stack = [(root, False)]
    while stack:
        node, is_left = stack.pop()
        if node.left is None and node.right is None:
            if is_left:
                total += node.val
            continue
        if node.left is not None:
            stack.append((node.left, True))
        if node.right is not None:
            stack.append((node.right, False))
    return total
