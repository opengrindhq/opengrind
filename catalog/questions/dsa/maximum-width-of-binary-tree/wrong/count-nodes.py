def width_of_binary_tree(root):
    # Wrong on purpose: counts the nodes on each row and ignores the empty spots between them.
    best = 0
    row = [root] if root is not None else []
    while row:
        best = max(best, len(row))
        next_row = []
        for node in row:
            if node.left is not None:
                next_row.append(node.left)
            if node.right is not None:
                next_row.append(node.right)
        row = next_row
    return best
