def range_sum_b_s_t(root: TreeNode, low: int, high: int) -> int:
    total = 0
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        if low <= node.val <= high:
            total += node.val
        # The left side holds only smaller values, the right side only larger ones.
        if node.val > low and node.left is not None:
            stack.append(node.left)
        if node.val < high and node.right is not None:
            stack.append(node.right)
    return total
