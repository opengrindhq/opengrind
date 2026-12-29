def deepest_left_leaf(root: TreeNode) -> int:
    best = -1
    depth = 0
    while True:
        depth += 1
        level_best = -1
        reached = []
        stack = [(root, 1, False)]
        while stack:
            node, d, is_left = stack.pop()
            if d == depth:
                reached.append(node)
                if is_left and node.left is None and node.right is None:
                    level_best = max(level_best, node.val)
            else:
                if node.left is not None:
                    stack.append((node.left, d + 1, True))
                if node.right is not None:
                    stack.append((node.right, d + 1, False))
        # No node is this deep, so the walk before this one was the last useful one.
        if not reached:
            return best
        if level_best != -1:
            best = level_best
