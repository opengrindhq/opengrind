def max_depth(root: TreeNode | None) -> int:
    # Wrong on purpose: walks down, preferring the left child, and stops at the first leaf.
    if root is None:
        return 0
    node = root
    depth = 0
    while True:
        depth += 1
        nxt = node.left if node.left is not None else node.right
        if nxt is None:
            return depth
        node = nxt
