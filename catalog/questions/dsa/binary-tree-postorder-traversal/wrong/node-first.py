def postorder_traversal(root):
    # Wrong on purpose: records each node before its subtrees.
    result = []

    def visit(node):
        if node is None:
            return
        result.append(node.val)
        visit(node.left)
        visit(node.right)

    visit(root)
    return result
