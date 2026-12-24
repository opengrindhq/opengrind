def vertical_order(root):
    # Wrong on purpose: visits depth first, so a deep node can be listed in its column before a shallower one.
    if root is None:
        return []
    columns = {}

    def walk(node, col):
        columns.setdefault(col, []).append(node.val)
        if node.left:
            walk(node.left, col - 1)
        if node.right:
            walk(node.right, col + 1)

    walk(root, 0)
    return [columns[c] for c in sorted(columns)]
