def deepest_left_leaf(root: TreeNode) -> int:
    # Wrong on purpose: on the deepest layer, keep the first left leaf found, not the largest.
    best = -1
    level = [(root, False)]
    while level:
        level_best = -1
        next_level = []
        for node, is_left in level:
            if is_left and node.left is None and node.right is None and level_best == -1:
                level_best = node.val
            if node.left is not None:
                next_level.append((node.left, True))
            if node.right is not None:
                next_level.append((node.right, False))
        if level_best != -1:
            best = level_best
        level = next_level
    return best
