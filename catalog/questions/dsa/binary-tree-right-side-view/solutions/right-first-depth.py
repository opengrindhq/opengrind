def right_side_view(root):
    result = []

    def visit(node, depth):
        if node is None:
            return
        # result holds one value for each depth met so far, so the two are equal only at a new depth.
        if depth == len(result):
            result.append(node.val)
        below = depth + 1
        visit(node.right, below)
        visit(node.left, below)

    visit(root, 0)
    return result
