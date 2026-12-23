def generate(num_rows):
    rows = []
    for i in range(num_rows):
        row = [1] * (i + 1)  # both ends are 1; the middle is written below
        for j in range(1, i):
            above_left = rows[i - 1][j - 1]
            above = rows[i - 1][j]
            row[j] = above_left + above
        rows.append(row)
    return rows
