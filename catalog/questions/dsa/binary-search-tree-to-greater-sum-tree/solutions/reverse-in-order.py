def bst_to_gst(root):
    total = 0

    def visit(node):
        nonlocal total
        if node is None:
            return
        visit(node.right)
        original = node.val
        total += original
        node.val = total
        visit(node.left)

    visit(root)
    return root
