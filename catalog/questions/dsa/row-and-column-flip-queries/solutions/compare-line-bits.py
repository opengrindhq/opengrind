def flip_queries(m: int, n: int, queries: list[list[int]]) -> list[int]:
    # 1 for a line flipped an odd number of times, 0 for any other. Slot 0 is unused.
    row_bit = [0] * (m + 1)
    col_bit = [0] * (n + 1)
    out = []
    for kind, axis, idx in queries:
        if kind == 1:
            if axis == 0:
                row_bit[idx] ^= 1
            else:
                col_bit[idx] ^= 1
        elif axis == 0:
            # A cell is 0 when its row bit equals its column bit.
            zeros = sum(col_bit[c] == row_bit[idx] for c in range(1, n + 1))
            out.append(zeros)
        else:
            zeros = sum(row_bit[r] == col_bit[idx] for r in range(1, m + 1))
            out.append(zeros)
    return out
