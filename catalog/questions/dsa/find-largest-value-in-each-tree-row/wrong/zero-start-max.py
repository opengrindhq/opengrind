def largest_values(root):
    result = []
    row = [root] if root is not None else []
    while row:
        best = 0
        next_row = []
        for node in row:
            best = max(best, node.val)
            if node.left is not None:
                next_row.append(node.left)
            if node.right is not None:
                next_row.append(node.right)
        result.append(best)
        row = next_row
    return result
