def postorder_traversal(root):
    # Wrong on purpose: records the node between its two subtrees.
    result = []

    def visit(node):
        if node is None:
            return
        visit(node.left)
        result.append(node.val)
        visit(node.right)

    visit(root)
    return result
