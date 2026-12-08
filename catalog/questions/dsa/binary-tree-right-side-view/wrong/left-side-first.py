def right_side_view(root):
    # Wrong on purpose: the left child is visited first, so the first node on each level is the leftmost one.
    result = []

    def visit(node, depth):
        if node is None:
            return
        if depth == len(result):
            result.append(node.val)
        visit(node.left, depth + 1)
        visit(node.right, depth + 1)

    visit(root, 0)
    return result
