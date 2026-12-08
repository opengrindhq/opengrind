def average_of_subtree(root):
    def totals(node):
        if node is None:
            return 0, 0
        ls, lc = totals(node.left)
        rs, rc = totals(node.right)
        return ls + rs + node.val, lc + rc + 1

    def count_from(node):
        if node is None:
            return 0
        total, size = totals(node)
        return (1 if node.val == total // size else 0) + count_from(node.left) + count_from(node.right)

    return count_from(root)
