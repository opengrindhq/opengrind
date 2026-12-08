def max_depth(root: TreeNode | None) -> int:
    # Wrong on purpose: follows only left children, so a deep right side is never seen.
    depth = 0
    node = root
    while node is not None:
        depth += 1
        node = node.left
    return depth
