def range_sum_b_s_t(root: TreeNode, low: int, high: int) -> int:
    total = 0
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        if low <= node.val <= high:
            total += node.val
        if node.val > low:
            stack.append(node.left)
        if node.val < high:
            stack.append(node.right)
    return total
