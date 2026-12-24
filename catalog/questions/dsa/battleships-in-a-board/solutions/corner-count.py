def count_battleships(board):
    count = 0
    for r, row in enumerate(board):
        for c, cell in enumerate(row):
            if cell != "X":
                continue
            above = left = False
            if r > 0:
                above = board[r - 1][c] == "X"
            if c > 0:
                left = row[c - 1] == "X"
            if not above and not left:
                count += 1
    return count
