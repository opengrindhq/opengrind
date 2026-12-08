def minimum_operations(root: TreeNode) -> int:
    total = 0
    level = [root]
    while level:
        values = [node.val for node in level]
        target = sorted(values)
        misplaced = sum(1 for a, b in zip(values, target) if a != b)
        # Assumes every swap puts two values in place.
        total += misplaced // 2
        level = [child for node in level for child in (node.left, node.right) if child is not None]
    return total
