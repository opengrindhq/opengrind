def postorder_traversal(root):
    # Wrong on purpose: visits the right subtree before the left one.
    result = []

    def visit(node):
        if node is None:
            return
        visit(node.right)
        visit(node.left)
        result.append(node.val)

    visit(root)
    return result
