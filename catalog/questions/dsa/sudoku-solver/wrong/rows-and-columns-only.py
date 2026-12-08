def solve_sudoku(board: list[list[str]]) -> None:
    # Wrong on purpose: a digit is checked against its row and column, and the 3 by 3 boxes are forgotten.
    blanks = [(r, c) for r in range(9) for c in range(9) if board[r][c] == "."]

    def fits(r, c, d):
        return d not in board[r] and all(board[i][c] != d for i in range(9))

    def fill(k):
        if k == len(blanks):
            return True
        r, c = blanks[k]
        for d in "123456789":
            if fits(r, c, d):
                board[r][c] = d
                if fill(k + 1):
                    return True
        board[r][c] = "."
        return False

    fill(0)
