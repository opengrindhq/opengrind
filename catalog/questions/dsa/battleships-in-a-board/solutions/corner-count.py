def count_battleships(board):
    count = 0
    for r, row in enumerate(board):
        for c, cell in enumerate(row):
            if cell != "X":
                continue
            above_is_ship = r > 0 and board[r - 1][c] == "X"
            left_is_ship = c > 0 and row[c - 1] == "X"
            if not above_is_ship and not left_is_ship:
                count += 1
    return count
