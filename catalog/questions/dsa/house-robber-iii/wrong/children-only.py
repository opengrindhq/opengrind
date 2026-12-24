def rob(root):
    # Wrong on purpose: a skipped chest takes its children's opened totals and never their skipped ones.
    def visit(node):
        if node is None:
            return 0, 0
        opened_left, skipped_left = visit(node.left)
        opened_right, skipped_right = visit(node.right)
        opened = node.val + skipped_left + skipped_right
        skipped = opened_left + opened_right
        return opened, skipped

    totals = visit(root)
    return max(totals)
