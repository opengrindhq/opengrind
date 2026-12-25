def min_diff_in_b_s_t(root: TreeNode) -> int:
    # Wrong on purpose: each node is compared only with its parent, never with a node further up.
    best = float("inf")
    stack = [root]
    while stack:
        node = stack.pop()
        for child in (node.left, node.right):
            if child is not None:
                gap = abs(child.val - node.val)
                best = min(best, gap)
                stack.append(child)
    return best
