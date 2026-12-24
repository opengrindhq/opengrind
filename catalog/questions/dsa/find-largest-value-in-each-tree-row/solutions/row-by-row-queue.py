def largest_values(root):
    result = []
    row = [root] if root is not None else []
    while row:
        # Start from a value in this row, not from 0: every value may be negative.
        best = row[0].val
        next_row = []
        for node in row:
            if node.val > best:
                best = node.val
            if node.left is not None:
                next_row.append(node.left)
            if node.right is not None:
                next_row.append(node.right)
        result.append(best)
        row = next_row
    return result
