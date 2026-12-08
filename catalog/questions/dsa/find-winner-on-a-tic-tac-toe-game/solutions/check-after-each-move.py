def tictactoe(moves: list[list[int]]) -> str:
    board = [[""] * 3 for _ in range(3)]
    for i, (row, col) in enumerate(moves):
        mark = "X" if i % 2 == 0 else "O"
        board[row][col] = mark
        row_win = all(board[row][k] == mark for k in range(3))
        col_win = all(board[k][col] == mark for k in range(3))
        main_win = row == col and all(board[k][k] == mark for k in range(3))
        anti_win = row + col == 2 and all(board[k][2 - k] == mark for k in range(3))
        if row_win or col_win or main_win or anti_win:
            return "A" if mark == "X" else "B"
    return "Draw" if len(moves) == 9 else "Pending"
