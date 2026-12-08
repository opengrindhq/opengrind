def solve_sudoku(board: list[list[str]]) -> None:
    # Wrong on purpose: each blank takes the first digit that fits, and no earlier choice is ever undone.
    for r in range(9):
        for c in range(9):
            if board[r][c] != ".":
                continue
            box = [board[3 * (r // 3) + i][3 * (c // 3) + j] for i in range(3) for j in range(3)]
            used = set(board[r]) | {board[i][c] for i in range(9)} | set(box)
            for d in "123456789":
                if d not in used:
                    board[r][c] = d
                    break
