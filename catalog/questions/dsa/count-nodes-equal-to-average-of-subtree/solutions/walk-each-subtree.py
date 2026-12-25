def average_of_subtree(root):
    count = 0

    def totals(node):
        # Adds up the whole subtree, from nothing.
        if node is None:
            return 0, 0
        left_sum, left_size = totals(node.left)
        right_sum, right_size = totals(node.right)
        return left_sum + right_sum + node.val, left_size + right_size + 1

    def visit(node):
        nonlocal count
        if node is None:
            return
        total, size = totals(node)
        average = total // size
        matches = node.val == average
        if matches:
            count += 1
        visit(node.left)
        visit(node.right)

    visit(root)
    return count
