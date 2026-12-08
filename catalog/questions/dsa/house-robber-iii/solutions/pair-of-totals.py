def rob(root):
    def visit(node):
        # (best total with this chest opened, best total with it skipped)
        if node is None:
            return 0, 0
        taken_left, skipped_left = visit(node.left)
        taken_right, skipped_right = visit(node.right)
        taken = node.val + skipped_left + skipped_right
        skipped = max(taken_left, skipped_left) + max(taken_right, skipped_right)
        return taken, skipped

    taken, skipped = visit(root)
    return max(taken, skipped)
