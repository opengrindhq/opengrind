def average_of_subtree(root):
    count = 0

    def visit(node):
        # Returns only the average of the subtree at node.
        nonlocal count
        if node is None:
            return None
        left = visit(node.left)
        right = visit(node.right)
        total = node.val
        parts = 1
        if left is not None:
            total += left
            parts += 1
        if right is not None:
            total += right
            parts += 1
        average = total // parts
        matches = node.val == average
        if matches:
            count += 1
        return average

    visit(root)
    return count
