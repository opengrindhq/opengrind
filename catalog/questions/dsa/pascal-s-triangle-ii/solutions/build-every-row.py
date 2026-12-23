def get_row(row_index: int) -> list[int]:
    rows = [[1]]
    for i in range(1, row_index + 1):
        above = rows[i - 1]
        row = [1]
        rows.append(row)
        for j in range(1, i):
            left = above[j - 1]
            right = above[j]
            entry = left + right
            row.append(entry)
        row.append(1)
    return rows[row_index]
