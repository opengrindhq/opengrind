def vertical_traversal(root: TreeNode) -> list[list[int]]:
    # Wrong on purpose: a cell keeps the order the level walk met its nodes, not their values.
    if root is None:
        return []
    entries = []
    queue = [(root, 0)]
    head = 0
    while head < len(queue):
        node, col = queue[head]
        head += 1
        entries.append((col, node.val))
        if node.left:
            queue.append((node.left, col - 1))
        if node.right:
            queue.append((node.right, col + 1))
    columns = sorted(set(col for col, _ in entries))
    return [[val for col, val in entries if col == c] for c in columns]
