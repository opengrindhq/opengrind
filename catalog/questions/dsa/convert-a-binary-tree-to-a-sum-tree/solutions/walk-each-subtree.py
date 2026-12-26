def to_sum_tree(root):
    def subtree_total(node):
        if node is None:
            return 0
        return node.val + subtree_total(node.left) + subtree_total(node.right)

    def visit(node):
        if node is None:
            return
        left = subtree_total(node.left)
        right = subtree_total(node.right)
        new_value = left + right
        node.val = new_value
        visit(node.left)
        visit(node.right)

    visit(root)
    return root
