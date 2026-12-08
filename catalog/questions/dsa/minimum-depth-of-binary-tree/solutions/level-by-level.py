def min_depth(root):
    if root is None:
        return 0
    level = [root]
    depth = 0
    while level:
        depth += 1
        next_level = []
        for node in level:
            if node.left is None and node.right is None:
                return depth
            if node.left is not None:
                next_level.append(node.left)
            if node.right is not None:
                next_level.append(node.right)
        level = next_level
    return depth
