def get_row(row_index: int) -> list[int]:
    rows = [[1]]
    for _ in range(row_index):
        above = rows[-1]
        rows.append([1] + [above[j] + above[j + 1] for j in range(len(above) - 1)] + [1])
    return rows[row_index]
