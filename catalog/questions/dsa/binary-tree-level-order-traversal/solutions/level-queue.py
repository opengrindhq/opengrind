def level_order(root: TreeNode) -> list[list[int]]:
    result = []
    level = [root] if root is not None else []
    while level:
        values = []
        next_level = []
        # Parents are read left to right, each adding its left child before its right one,
        # so the next depth comes out left to right too.
        for node in level:
            values.append(node.val)
            if node.left is not None:
                next_level.append(node.left)
            if node.right is not None:
                next_level.append(node.right)
        result.append(values)
        level = next_level
    return result
