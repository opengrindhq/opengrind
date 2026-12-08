def place_rooks(n: int, rooks: list[list[int]]) -> list[list[int]]:
    used_rows = [False] * n
    used_cols = [False] * n
    for row, col in rooks:
        used_rows[row] = True
        used_cols[col] = True
    free_rows = [i for i in range(n) if not used_rows[i]]
    free_cols = [i for i in range(n) if not used_cols[i]]
    return [[row, col] for row, col in zip(free_rows, free_cols)]
