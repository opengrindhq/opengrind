def width_of_binary_tree(root):
    best = 0
    row = [root]
    while any(node is not None for node in row):
        filled = [i for i, node in enumerate(row) if node is not None]
        first = filled[0]
        last = filled[-1]
        width = last - first + 1
        best = max(best, width)
        next_row = []
        for node in row:
            next_row.append(node.left if node is not None else None)
            next_row.append(node.right if node is not None else None)
        row = next_row
    return best
