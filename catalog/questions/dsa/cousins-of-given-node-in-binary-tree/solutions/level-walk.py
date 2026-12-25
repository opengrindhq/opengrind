def find_cousins(root: TreeNode, target: int) -> list[int]:
    # Each entry is a node with its parent. The root has no parent.
    level = [(root, None)]
    while level:
        for node, parent in level:
            if node.val == target:
                target_parent = parent
                cousins = []
                # The target and its sibling share target_parent. Every other node here is a cousin.
                for other, other_parent in level:
                    if other_parent is not target_parent:
                        cousins.append(other.val)
                return sorted(cousins)
        level = [(child, node) for node, _ in level for child in (node.left, node.right) if child]
    return []
