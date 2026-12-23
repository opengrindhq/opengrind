def solve_sudoku(board: list[list[str]]) -> None:
    blanks = [(r, c) for r in range(9) for c in range(9) if board[r][c] == "."]

    def fill(k):
        if k == len(blanks):
            return True
        r, c = blanks[k]
        top, left = 3 * (r // 3), 3 * (c // 3)  # the corner of its box
        used = {d for i in range(9) for d in (board[r][i], board[i][c], board[top + i // 3][left + i % 3])}
        options = [d for d in "123456789" if d not in used]
        for d in options:
            board[r][c] = d
            if fill(k + 1):
                return True
        # Every digit that fits here has failed: leave it blank and go back.
        board[r][c] = "."
        return False

    fill(0)
