def largest_all_ones_subtree(tree):
    best = 0

    # Reports the size of the island with this node on top, or -1 when its subtree holds water.
    def visit(node):
        nonlocal best
        if node is None:
            return 0
        left = visit(node.left)
        right = visit(node.right)
        is_island = node.val == 1 and left >= 0 and right >= 0
        report = left + right + 1 if is_island else -1
        best = max(best, report)
        return report

    visit(tree)
    return best
