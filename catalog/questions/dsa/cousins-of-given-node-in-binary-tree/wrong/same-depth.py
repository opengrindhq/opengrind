def find_cousins(root: TreeNode, target: int) -> list[int]:
    # Wrong on purpose: every other node at the target's depth is returned, siblings included.
    level = [root]
    while level:
        if any(node.val == target for node in level):
            return sorted(node.val for node in level if node.val != target)
        level = [child for node in level for child in (node.left, node.right) if child]
    return []
