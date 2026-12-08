def vertical_traversal(root: TreeNode) -> list[list[int]]:
    # Wrong on purpose: ignores rows, so a deep node can land ahead of a higher one in its column.
    if root is None:
        return []
    entries = []
    stack = [(root, 0)]
    while stack:
        node, col = stack.pop()
        entries.append((col, node.val))
        if node.right:
            stack.append((node.right, col + 1))
        if node.left:
            stack.append((node.left, col - 1))
    columns = sorted(set(col for col, _ in entries))
    return [[val for col, val in entries if col == c] for c in columns]
