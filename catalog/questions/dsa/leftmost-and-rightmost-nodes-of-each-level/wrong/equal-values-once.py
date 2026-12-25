def corner_values(root):
    # Wrong on purpose: writes a level once when its first and last values are equal, comparing values rather than nodes.
    result = []
    if root is None:
        return result
    level = [root]
    while level:
        first, last = level[0].val, level[-1].val
        result.append(first)
        if first != last:
            result.append(last)
        next_level = []
        for node in level:
            if node.left is not None:
                next_level.append(node.left)
            if node.right is not None:
                next_level.append(node.right)
        level = next_level
    return result
