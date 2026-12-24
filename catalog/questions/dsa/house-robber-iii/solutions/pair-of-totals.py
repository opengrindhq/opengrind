def rob(root):
    # Returns (most gold from this subtree with this chest opened, most with it skipped).
    def visit(node):
        if node is None:
            return 0, 0
        opened_left, skipped_left = visit(node.left)
        opened_right, skipped_right = visit(node.right)
        opened = node.val + skipped_left + skipped_right
        best_left = max(opened_left, skipped_left)
        best_right = max(opened_right, skipped_right)
        skipped = best_left + best_right
        return opened, skipped

    totals = visit(root)
    return max(totals)
