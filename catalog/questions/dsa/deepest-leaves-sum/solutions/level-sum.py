def deepest_leaves_sum(root):
    level = [root]
    total = 0
    while level:
        # Every level starts a new total, so only the last level's total survives.
        total = 0
        below = []
        for node in level:
            total += node.val
            if node.left is not None:
                below.append(node.left)
            if node.right is not None:
                below.append(node.right)
        level = below
    return total
