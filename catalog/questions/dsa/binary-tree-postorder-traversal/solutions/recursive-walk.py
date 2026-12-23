def postorder_traversal(root):
    result = []

    def visit(node):
        if node is None:
            return
        visit(node.left)
        visit(node.right)
        value = node.val
        result.append(value)

    visit(root)
    return result
