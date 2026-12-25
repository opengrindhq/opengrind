def inorder_traversal(root):
    out = []

    def visit(node):
        if node is None:
            return
        visit(node.left)
        value = node.val
        out.append(value)
        visit(node.right)

    visit(root)
    return out
