def range_sum_b_s_t(root: TreeNode, low: int, high: int) -> int:
    values = []
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        values.append(node.val)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    total = sum(v for v in values if low <= v <= high)
    return total
