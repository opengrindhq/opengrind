def min_diff_in_b_s_t(root: TreeNode) -> int:
    best = float("inf")
    prev = None
    stack = []
    node = root
    # Left, then node, then right: the values come out from smallest to largest.
    while node is not None or stack:
        while node is not None:
            stack.append(node)
            node = node.left
        node = stack.pop()
        if prev is not None:
            best = min(best, node.val - prev)
        prev = node.val
        node = node.right
    return best
