def width_of_binary_tree(root):
    best = 0
    row = [(root, 0)]
    while row:
        first = row[0][1]
        last = row[-1][1]
        width = last - first + 1
        best = max(best, width)
        next_row = []
        for node, pos in row:
            # Positions are measured from this row's first node, so they stay small on deep trees.
            rel = 2 * (pos - first)
            if node.left is not None:
                next_row.append((node.left, rel))
            if node.right is not None:
                next_row.append((node.right, rel + 1))
        row = next_row
    return best
