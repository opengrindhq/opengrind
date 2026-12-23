def solve_n_queens(n: int) -> list[list[str]]:
    # Wrong on purpose: a new queen is checked only against the queen in the row above.
    boards = []
    columns = []

    def place(row: int) -> None:
        if row == n:
            board = ["." * c + "Q" + "." * (n - c - 1) for c in columns]
            boards.append(board)
            return
        for col in range(n):
            if columns and (col == columns[-1] or abs(col - columns[-1]) == 1):
                continue
            columns.append(col)
            place(row + 1)
            columns.pop()

    place(0)
    return boards
