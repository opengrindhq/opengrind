def minimum_operations(root: TreeNode) -> int:
    total = 0
    level = [root]
    while level:
        values = [node.val for node in level]
        target = sorted(values)
        for i in range(len(values)):
            if values[i] != target[i]:
                j = values.index(target[i], i)
                values[i], values[j] = values[j], values[i]
                total += 1
        level = [child for node in level for child in (node.left, node.right) if child is not None]
    return total
