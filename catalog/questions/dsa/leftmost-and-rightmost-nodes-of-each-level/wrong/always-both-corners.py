def corner_values(root):
    # Wrong on purpose: special-cases a tree that is a single node and writes its value twice.
    result = []
    if root is None:
        return result
    if root.left is None and root.right is None:
        return [root.val, root.val]
    level = [root]
    while level:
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
