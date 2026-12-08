def solve_sudoku(board: list[list[str]]) -> None:
    blanks = [(r, c) for r in range(9) for c in range(9) if board[r][c] == "."]

    def fits(r, c, d):
        top, left = 3 * (r // 3), 3 * (c // 3)
        return (d not in board[r]
                and all(board[i][c] != d for i in range(9))
                and all(board[i][j] != d for i in range(top, top + 3) for j in range(left, left + 3)))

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
