def tictactoe(moves: list[list[int]]) -> str:
    rows = [0] * 3
    cols = [0] * 3
    diagonal = 0
    anti_diagonal = 0
    for i, (row, col) in enumerate(moves):
        mark = "X" if i % 2 == 0 else "O"
        step = 1 if mark == "X" else -1
        rows[row] += step
        cols[col] += step
        if row == col:
            diagonal += step
        if row + col == 2:
            anti_diagonal += step
        totals = (rows[row], cols[col], diagonal, anti_diagonal)
        if 3 in totals:
            return "A"
        if -3 in totals:
            return "B"
    return "Draw" if len(moves) == 9 else "Pending"
