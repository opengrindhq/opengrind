def solve_n_queens(n: int) -> list[list[str]]:
    # Wrong on purpose: stops as soon as one full board is found.
    columns = []
    used_cols = set()
    used_diag = set()
    used_anti = set()

    def place(row: int):
        if row == n:
            return ["." * c + "Q" + "." * (n - c - 1) for c in columns]
        for col in range(n):
            if col in used_cols or row - col in used_diag or row + col in used_anti:
                continue
            columns.append(col)
            used_cols.add(col)
            used_diag.add(row - col)
            used_anti.add(row + col)
            found = place(row + 1)
            if found:
                return found
            columns.pop()
            used_cols.remove(col)
            used_diag.remove(row - col)
            used_anti.remove(row + col)
        return None

    board = place(0)
    return [board] if board else []
