def zigzag_level_order(root: TreeNode) -> list[list[int]]:
    # Wrong on purpose: the root's level is read right to left, so the direction is one level out.
    result = []
    level = [root] if root is not None else []
    left_to_right = True
    while level:
        values = [node.val for node in level]
        if left_to_right:
            values.reverse()
        result.append(values)
        next_level = []
        for node in level:
            if node.left is not None:
                next_level.append(node.left)
            if node.right is not None:
                next_level.append(node.right)
        level = next_level
        left_to_right = not left_to_right
    return result
