def vertical_traversal(root: TreeNode) -> list[list[int]]:
    if root is None:
        return []
    records = []
    stack = [(root, 0, 0)]
    while stack:
        node, col, row = stack.pop()
        records.append((col, row, node.val))
        if node.left:
            stack.append((node.left, col - 1, row + 1))
        if node.right:
            stack.append((node.right, col + 1, row + 1))
    records.sort()
    result = []
    current = None
    for col, _, val in records:
        if col != current:
            result.append([])
            current = col
        result[-1].append(val)
    return result
