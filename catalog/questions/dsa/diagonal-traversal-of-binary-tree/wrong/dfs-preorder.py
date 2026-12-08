def diagonal_traversal(root: TreeNode) -> list[int]:
    # Wrong on purpose: depth-first order, so a deep node can land before a shallower one on the same diagonal.
    buckets = {}

    def visit(node, diagonal):
        if node is None:
            return
        buckets.setdefault(diagonal, []).append(node.val)
        visit(node.left, diagonal + 1)
        visit(node.right, diagonal)

    visit(root, 0)
    result = []
    for diagonal in sorted(buckets):
        result.extend(buckets[diagonal])
    return result
