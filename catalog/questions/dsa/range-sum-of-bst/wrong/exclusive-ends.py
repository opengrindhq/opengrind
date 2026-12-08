def range_sum_b_s_t(root: TreeNode, low: int, high: int) -> int:
    total = 0
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        if low < node.val < high:
            total += node.val
        stack.append(node.left)
        stack.append(node.right)
    return total
