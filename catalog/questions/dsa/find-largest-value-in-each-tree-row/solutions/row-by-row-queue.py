def largest_values(root):
    result = []
    row = [root] if root is not None else []
    while row:
        result.append(max(node.val for node in row))
        next_row = []
        for node in row:
            if node.left is not None:
                next_row.append(node.left)
            if node.right is not None:
                next_row.append(node.right)
        row = next_row
    return result
