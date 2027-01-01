def wave_order(grid: list[list[int]]) -> list[int]:
    out = []
    for i, row in enumerate(grid):
        start = len(out)  # where this row's values begin in out
        for j in range(len(row)):
            value = row[j]
            at = len(out) if i % 2 == 0 else start
            out.insert(at, value)
    return out
