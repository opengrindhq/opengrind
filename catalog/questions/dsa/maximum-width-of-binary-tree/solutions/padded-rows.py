def width_of_binary_tree(root):
    best = 0
    row = [root]
    while any(node is not None for node in row):
        filled = [i for i, node in enumerate(row) if node is not None]
        best = max(best, filled[-1] - filled[0] + 1)
        next_row = []
        for node in row:
            next_row.append(node.left if node is not None else None)
            next_row.append(node.right if node is not None else None)
        row = next_row
    return best
