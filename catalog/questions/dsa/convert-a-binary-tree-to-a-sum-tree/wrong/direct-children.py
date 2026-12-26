def to_sum_tree(root):
    def visit(node):
        if node is None:
            return
        left = node.left.val if node.left is not None else 0
        right = node.right.val if node.right is not None else 0
        new_value = left + right
        node.val = new_value
        visit(node.left)
        visit(node.right)

    visit(root)
    return root
