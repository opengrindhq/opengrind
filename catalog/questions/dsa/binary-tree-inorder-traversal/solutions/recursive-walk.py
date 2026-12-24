def inorder_traversal(root):
    result = []

    def visit(node):
        if node is None:
            return
        visit(node.left)
        value = node.val
        result.append(value)
        visit(node.right)

    visit(root)
    return result
