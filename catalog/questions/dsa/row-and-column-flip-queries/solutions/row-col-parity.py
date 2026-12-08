def flip_queries(m: int, n: int, queries: list[list[int]]) -> list[int]:
    row_bit = [0] * (m + 1)
    col_bit = [0] * (n + 1)
    ones_rows = 0  # rows whose flip bit is set
    ones_cols = 0
    out = []
    for kind, axis, idx in queries:
        if kind == 1:
            if axis == 0:
                row_bit[idx] ^= 1
                ones_rows += 1 if row_bit[idx] else -1
            else:
                col_bit[idx] ^= 1
                ones_cols += 1 if col_bit[idx] else -1
        elif axis == 0:
            # A cell is 0 when its row bit equals its column bit.
            out.append(n - ones_cols if row_bit[idx] == 0 else ones_cols)
        else:
            out.append(m - ones_rows if col_bit[idx] == 0 else ones_rows)
    return out
