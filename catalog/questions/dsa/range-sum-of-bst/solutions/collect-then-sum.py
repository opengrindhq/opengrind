def range_sum_b_s_t(root: TreeNode, low: int, high: int) -> int:
    values = []
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        values.append(node.val)
        stack.append(node.left)
        stack.append(node.right)
    return sum(v for v in values if low <= v <= high)
