def deepest_leaves_sum(root):
    # Wrong on purpose: adds every leaf, whatever its depth.
    total = 0
    stack = [root]
    while stack:
        node = stack.pop()
        if node.left is None and node.right is None:
            total += node.val
        for child in (node.left, node.right):
            if child is not None:
                stack.append(child)
    return total
