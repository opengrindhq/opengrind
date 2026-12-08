def average_of_subtree(root):
    count = 0

    def visit(node):
        nonlocal count
        if node is None:
            return 0, 0
        ls, lc = visit(node.left)
        rs, rc = visit(node.right)
        total = ls + rs + node.val
        size = lc + rc + 1
        if node.val == round(total / size):
            count += 1
        return total, size

    visit(root)
    return count
