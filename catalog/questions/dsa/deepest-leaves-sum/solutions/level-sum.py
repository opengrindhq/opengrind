def deepest_leaves_sum(root):
    below = [root]
    total = 0
    while below:
        level = below
        below = []
        # Every level starts a new total, so only the last level's total survives.
        total = 0
        for node in level:
            total += node.val
            if node.left is not None:
                below.append(node.left)
            if node.right is not None:
                below.append(node.right)
    return total
