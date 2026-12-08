def solve_n_queens(n: int) -> list[list[str]]:
    boards = []
    columns = []  # the column of the queen in each row placed so far
    used_cols = set()
    used_diag = set()  # row - column
    used_anti = set()  # row + column

    def place(row: int) -> None:
        if row == n:
            boards.append(["." * c + "Q" + "." * (n - c - 1) for c in columns])
            return
        for col in range(n):
            if col in used_cols or row - col in used_diag or row + col in used_anti:
                continue
            columns.append(col)
            used_cols.add(col)
            used_diag.add(row - col)
            used_anti.add(row + col)
            place(row + 1)
            columns.pop()
            used_cols.remove(col)
            used_diag.remove(row - col)
            used_anti.remove(row + col)

    place(0)
    return boards
