def inorder_traversal(root):
    # Wrong on purpose: walks the right side before the left.
    result = []
    def visit(node):
        if node is None:
            return
        visit(node.right)
        result.append(node.val)
        visit(node.left)
    visit(root)
    return result
