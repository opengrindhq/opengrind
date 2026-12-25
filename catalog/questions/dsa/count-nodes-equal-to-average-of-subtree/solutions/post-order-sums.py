def average_of_subtree(root):
    count = 0

    def visit(node):
        # Returns the sum and the size of the subtree at node.
        nonlocal count
        if node is None:
            return 0, 0
        left_sum, left_size = visit(node.left)
        right_sum, right_size = visit(node.right)
        total = left_sum + right_sum + node.val
        size = left_size + right_size + 1
        average = total // size
        matches = node.val == average
        if matches:
            count += 1
        return total, size

    visit(root)
    return count
