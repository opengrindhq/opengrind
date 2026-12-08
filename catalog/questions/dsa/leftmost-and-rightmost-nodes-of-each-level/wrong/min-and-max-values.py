def corner_values(root):
    # Wrong on purpose: reports the smallest and largest value of each level, not the far left and far right nodes.
    result = []
    if root is None:
        return result
    level = [root]
    while level:
        vals = [node.val for node in level]
        if len(vals) == 1:
            result.append(vals[0])
        else:
            result.append(min(vals))
            result.append(max(vals))
        next_level = []
        for node in level:
            if node.left is not None:
                next_level.append(node.left)
            if node.right is not None:
                next_level.append(node.right)
        level = next_level
    return result
