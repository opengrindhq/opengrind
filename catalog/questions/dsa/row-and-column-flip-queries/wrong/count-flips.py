def flip_queries(m: int, n: int, queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: counts how many times each line was flipped, ignoring the crossing lines.
    row_flips = [0] * (m + 1)
    col_flips = [0] * (n + 1)
    out = []
    for kind, axis, idx in queries:
        if kind == 1:
            if axis == 0:
                row_flips[idx] += 1
            else:
                col_flips[idx] += 1
        elif axis == 0:
            out.append(n - row_flips[idx])
        else:
            out.append(m - col_flips[idx])
    return out
