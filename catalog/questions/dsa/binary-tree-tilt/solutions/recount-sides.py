def find_tilt(root):
    total = 0

    def subtree_sum(node):
        # Adds up every value in the subtree, from nothing.
        if node is None:
            return 0
        return node.val + subtree_sum(node.left) + subtree_sum(node.right)

    def visit(node):
        nonlocal total
        if node is None:
            return
        left = subtree_sum(node.left)
        right = subtree_sum(node.right)
        tilt = abs(left - right)
        total += tilt
        visit(node.left)
        visit(node.right)

    visit(root)
    return total
