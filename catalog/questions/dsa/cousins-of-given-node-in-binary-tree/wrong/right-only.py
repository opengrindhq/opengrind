def find_cousins(root: TreeNode, target: int) -> list[int]:
    # Wrong on purpose: only the nodes after the target on its level are kept.
    level = [(root, None)]
    while level:
        for i, (node, parent) in enumerate(level):
            if node.val == target:
                return sorted(n.val for n, p in level[i + 1:] if p is not parent)
        level = [(child, node) for node, _ in level for child in (node.left, node.right) if child]
    return []
