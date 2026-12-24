def count_battleships(board):
    # Wrong on purpose: counts every ship cell that has no ship cell to its left.
    count = 0
    for r, row in enumerate(board):
        for c, cell in enumerate(row):
            if cell == "X" and (c == 0 or row[c - 1] != "X"):
                count += 1
    return count
