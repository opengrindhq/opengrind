def min_moves_to_capture_the_queen(a: int, b: int, c: int, d: int, e: int, f: int) -> int:
    def between(x: int, lo: int, hi: int) -> bool:
        return min(lo, hi) < x < max(lo, hi)

    # The rook sees the queen along her row or column, unless the bishop stands in between on that line.
    rook_sees_queen = (a == e and not (c == a and between(d, b, f))) or (
        b == f and not (d == b and between(c, a, e))
    )
    # The bishop sees the queen along a diagonal, unless the rook stands in between on that diagonal.
    bishop_sees_queen = abs(c - e) == abs(d - f) and not (
        between(a, c, e) and (a - c) * (f - d) == (b - d) * (e - c)
    )
    if rook_sees_queen or bishop_sees_queen:
        return 1
    # Otherwise one white piece can slide onto a line with the queen, and capture from there.
    return 2
