def min_diff_in_b_s_t(root: TreeNode) -> int:
    pending = []
    best = float("inf")
    prev = None
    node = root
    # Left, then node, then right: the values come out from smallest to largest.
    while node is not None or pending:
        while node is not None:
            pending.append(node)
            node = node.left
        current = pending.pop()
        value = current.val
        if prev is not None:
            gap = value - prev
            best = min(best, gap)
        prev = value
        node = current.right
    return best
