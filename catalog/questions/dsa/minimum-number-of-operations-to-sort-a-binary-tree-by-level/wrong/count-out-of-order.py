def minimum_operations(root: TreeNode) -> int:
    total = 0
    level = [root]
    while level:
        values = [node.val for node in level]
        # Counts out-of-order pairs, which is the number of adjacent swaps, not arbitrary ones.
        total += sum(1 for i in range(len(values)) for j in range(i + 1, len(values)) if values[i] > values[j])
        level = [child for node in level for child in (node.left, node.right) if child is not None]
    return total
