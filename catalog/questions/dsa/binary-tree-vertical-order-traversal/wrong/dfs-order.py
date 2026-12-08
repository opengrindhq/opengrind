def vertical_order(root):
    # Wrong on purpose: visits depth first, so a deep node can be listed in its column before a shallower one.
    columns = {}

    def walk(node, col):
        if node is None:
            return
        columns.setdefault(col, []).append(node.val)
        walk(node.left, col - 1)
        walk(node.right, col + 1)

    walk(root, 0)
    return [columns[c] for c in sorted(columns)]
