def kth_smallest(root, k: int) -> int:
    # Wrong on purpose: counts the nodes in pre-order, not in sorted order.
    values = []
    stack = [root]
    while stack:
        node = stack.pop()
        values.append(node.val)
        if node.right is not None:
            stack.append(node.right)
        if node.left is not None:
            stack.append(node.left)
    return values[k - 1]
