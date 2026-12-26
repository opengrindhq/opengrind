def corner_values(root):
    result = []
    if root is None:
        return result
    level = [root]
    while level:
        # level reads left to right, so its first and last nodes are the two ends. A lone node is written once.
        result.append(level[0].val)
        if len(level) > 1:
            result.append(level[-1].val)
        next_level = []
        for node in level:
            if node.left is not None:
                next_level.append(node.left)
            if node.right is not None:
                next_level.append(node.right)
        level = next_level
    return result
