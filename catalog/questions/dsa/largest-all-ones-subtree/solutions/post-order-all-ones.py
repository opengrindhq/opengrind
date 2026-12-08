def largest_all_ones_subtree(tree):
    best = 0

    def visit(node):
        nonlocal best
        if node is None:
            return 0
        left = visit(node.left)
        right = visit(node.right)
        if node.val == 1 and left >= 0 and right >= 0:
            size = left + right + 1
            best = max(best, size)
            return size
        return -1

    visit(tree)
    return best
