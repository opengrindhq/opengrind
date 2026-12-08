def rob(root):
    # Wrong on purpose: a skipped chest takes its children's opened totals and never their skipped ones.
    def visit(node):
        if node is None:
            return 0, 0
        taken_left, skipped_left = visit(node.left)
        taken_right, skipped_right = visit(node.right)
        return node.val + skipped_left + skipped_right, taken_left + taken_right

    taken, skipped = visit(root)
    return max(taken, skipped)
