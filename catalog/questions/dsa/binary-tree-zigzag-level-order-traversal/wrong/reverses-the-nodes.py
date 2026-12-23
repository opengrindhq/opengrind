def zigzag_level_order(root: TreeNode) -> list[list[int]]:
    # Wrong on purpose: it turns the nodes around, not only the values, so the next level is gathered out of order.
    result = []
    level = [root] if root is not None else []
    while level:
        depth = len(result)
        if depth % 2 == 1:
            level.reverse()
        values = [node.val for node in level]
        result.append(values)
        next_level = []
        for node in level:
            if node.left is not None:
                next_level.append(node.left)
            if node.right is not None:
                next_level.append(node.right)
        level = next_level
    return result
