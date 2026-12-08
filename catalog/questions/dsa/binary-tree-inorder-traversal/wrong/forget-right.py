def inorder_traversal(root):
    # Wrong on purpose: never goes into a right subtree.
    result = []
    def visit(node):
        if node is None:
            return
        visit(node.left)
        result.append(node.val)
    visit(root)
    return result
