def bottom_view(root):
    # Wrong on purpose: a depth-first walk can meet a deep node before a higher one in the same column.
    seen = {}

    def visit(node, col):
        seen[col] = node.val
        if node.left:
            visit(node.left, col - 1)
        if node.right:
            visit(node.right, col + 1)

    visit(root, 0)
    return [seen[c] for c in sorted(seen)]
