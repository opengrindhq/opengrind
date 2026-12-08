def to_sum_tree(root):
    def subtree_sum(node):
        if node is None:
            return 0
        return node.val + subtree_sum(node.left) + subtree_sum(node.right)

    def visit(node):
        if node is None:
            return
        node.val = subtree_sum(node.left) + subtree_sum(node.right)
        visit(node.left)
        visit(node.right)

    visit(root)
    return root
