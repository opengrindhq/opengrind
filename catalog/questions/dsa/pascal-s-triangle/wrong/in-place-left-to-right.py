def generate(num_rows):
    # Wrong on purpose: one list is updated from left to right, so each entry reads a neighbour already changed.
    rows = []
    row = []
    for _ in range(num_rows):
        row.append(1)
        for j in range(1, len(row) - 1):
            row[j] = row[j] + row[j - 1]
        rows.append(list(row))
    return rows
