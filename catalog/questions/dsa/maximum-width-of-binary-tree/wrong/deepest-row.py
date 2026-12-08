def width_of_binary_tree(root):
    # Wrong on purpose: measures only the bottom row, assuming it is always the widest.
    row = [(root, 0)]
    while True:
        next_row = []
        for node, pos in row:
            if node.left is not None:
                next_row.append((node.left, 2 * pos))
            if node.right is not None:
                next_row.append((node.right, 2 * pos + 1))
        if not next_row:
            return row[-1][1] - row[0][1] + 1
        row = next_row
