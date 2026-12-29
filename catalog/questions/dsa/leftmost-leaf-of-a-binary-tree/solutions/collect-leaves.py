def leftmost_leaf(root):
    leaves = []

    def visit(node):
        if node.left is None and node.right is None:
            leaves.append(node.val)
        if node.left is not None:
            visit(node.left)
        if node.right is not None:
            visit(node.right)

    visit(root)
    return leaves[0]
