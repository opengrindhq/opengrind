def min_moves_to_capture_the_queen(a: int, b: int, c: int, d: int, e: int, f: int) -> int:
    def between(x: int, lo: int, hi: int) -> bool:
        return min(lo, hi) < x < max(lo, hi)

    # The rook needs the queen's row or column, without the bishop on that line between them.
    bishop_col_between = between(d, b, f)
    row_clear = a == e and not (c == a and bishop_col_between)
    bishop_row_between = between(c, a, e)
    column_clear = b == f and not (d == b and bishop_row_between)

    # The bishop needs a diagonal of the queen: as many rows away as columns, without the rook between them.
    rows_away = abs(c - e)
    cols_away = abs(d - f)
    rook_row_between = between(a, c, e)
    rook_on_diagonal = (a - c) * (f - d) == (b - d) * (e - c)
    diagonal_clear = rows_away == cols_away and not (rook_on_diagonal and rook_row_between)

    # With no clear line, one move always opens one, and the next move captures.
    moves = 1 if row_clear or column_clear or diagonal_clear else 2
    return moves
