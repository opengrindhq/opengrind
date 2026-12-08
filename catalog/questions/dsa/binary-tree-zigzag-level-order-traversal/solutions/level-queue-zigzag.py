def zigzag_level_order(root: TreeNode) -> list[list[int]]:
    result = []
    level = [root] if root is not None else []
    left_to_right = True
    while level:
        values = [node.val for node in level]
        if not left_to_right:
            values.reverse()
        result.append(values)
        # The level stays in left-to-right order; only the values written for it are turned around.
        next_level = []
        for node in level:
            if node.left is not None:
                next_level.append(node.left)
            if node.right is not None:
                next_level.append(node.right)
        level = next_level
        left_to_right = not left_to_right
    return result
