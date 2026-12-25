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
    best = float("inf")
    for i in range(1, len(values)):
        smaller = values[i - 1]
        larger = values[i]
        gap = larger - smaller
        best = min(best, gap)
    return best
