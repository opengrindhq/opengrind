def wave_order(grid: list[list[int]]) -> list[int]:
    out = []
    for i, row in enumerate(grid):
        last = len(row) - 1
        for t in range(len(row)):
            # t counts the cells read in this row; j is the column to read.
            j = t if i % 2 == 0 else last - t
            out.append(row[j])
    return out
