def min_diff_in_b_s_t(root: TreeNode) -> int:
    values = []
    stack = [root]
    while stack:
        node = stack.pop()
        values.append(node.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    values.sort()
    return min(b - a for a, b in zip(values, values[1:]))
