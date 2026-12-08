def zigzag_level_order(root: TreeNode) -> list[list[int]]:
    # Wrong on purpose: a plain level-by-level traversal, with the direction never switched.
    result = []
    level = [root] if root is not None else []
    while level:
        result.append([node.val for node in level])
        next_level = []
        for node in level:
            if node.left is not None:
                next_level.append(node.left)
            if node.right is not None:
                next_level.append(node.right)
        level = next_level
    return result
