def find_cousins(root: TreeNode, target: int) -> list[int]:
    level = [(root, None)]
    while level:
        for node, parent in level:
            if node.val == target:
                target_parent = parent
                return sorted(n.val for n, p in level if p is not target_parent)
        level = [(child, node) for node, _ in level for child in (node.left, node.right) if child]
    return []
