def find_cousins(root: TreeNode, target: int) -> list[int]:
    # Wrong on purpose: every other node at the target's depth is returned, its sibling included.
    level = [root]
    while level:
        if any(node.val == target for node in level):
            cousins = []
            for other in level:
                if other.val != target:
                    cousins.append(other.val)
            return sorted(cousins)
        level = [child for node in level for child in (node.left, node.right) if child]
    return []
