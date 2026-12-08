def level_order(root: TreeNode) -> list[list[int]]:
    result = []
    level = [root] if root is not None else []
    while level:
        result.append([node.val for node in level])
        level = [child for node in level for child in (node.left, node.right) if child is not None]
    return result
