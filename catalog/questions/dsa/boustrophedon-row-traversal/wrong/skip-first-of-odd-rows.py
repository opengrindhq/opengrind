def wave_order(grid: list[list[int]]) -> list[int]:
    # Wrong on purpose: the reversed walk stops one cell early and misses column 0.
    out = []
    for i, row in enumerate(grid):
        if i % 2 == 0:
            out.extend(row)
        else:
            for j in range(len(row) - 1, 0, -1):
                out.append(row[j])
    return out
