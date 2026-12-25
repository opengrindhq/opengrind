def level_order_bottom(root: TreeNode) -> list[list[int]]:
    level = [root] if root else []
    groups = []
    while level:
        values = []
        next_level = []
        # Parents are read left to right, each adding its left child before its right one,
        # so the next depth comes out left to right too.
        for node in level:
            values.append(node.val)
            if node.left:
                next_level.append(node.left)
            if node.right:
                next_level.append(node.right)
        groups.append(values)
        level = next_level
    # The groups were saved from the root down. The answer wants the deepest first.
    groups.reverse()
    return groups
