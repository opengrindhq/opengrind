def bst_to_gst(root):
    total = 0

    def visit(node):
        nonlocal total
        if node is None:
            return
        visit(node.left)
        total += node.val
        node.val = total
        visit(node.right)

    visit(root)
    return root
