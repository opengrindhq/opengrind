def level_order(root: TreeNode) -> list[list[int]]:
    # Wrong on purpose: only the left child of each node is followed.
    result = []
    level = [root] if root is not None else []
    while level:
        result.append([node.val for node in level])
        level = [node.left for node in level if node.left is not None]
    return result
