def preorder_traversal(root):
    out = []

    def visit(node):
        if node is None:
            return
        value = node.val
        out.append(value)
        visit(node.left)
        visit(node.right)

    visit(root)
    return out
