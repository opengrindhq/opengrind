def deepest_leaves_sum(root):
    level = [root]
    while True:
        below = [child for node in level for child in (node.left, node.right) if child is not None]
        if not below:
            return sum(node.val for node in level)
        level = below
