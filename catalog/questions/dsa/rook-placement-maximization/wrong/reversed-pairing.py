def place_rooks(n: int, rooks: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: the free columns are paired from the right, so the first new rook takes a large column.
    used_rows = {row for row, _ in rooks}
    used_cols = {col for _, col in rooks}
    free_rows = [i for i in range(n) if i not in used_rows]
    free_cols = [i for i in range(n) if i not in used_cols]
    free_cols.reverse()
    return [[row, col] for row, col in zip(free_rows, free_cols)]
