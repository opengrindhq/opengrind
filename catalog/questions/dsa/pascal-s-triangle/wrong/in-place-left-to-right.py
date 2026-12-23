def generate(num_rows):
    # Wrong on purpose: one list is updated from left to right, so from the third entry on it reads a neighbour already changed.
    rows = []
    row = []
    for _ in range(num_rows):
        row.append(1)
        for j in range(1, len(row) - 1):
            left = row[j - 1]
            own = row[j]
            row[j] = left + own
        rows.append(list(row))
    return rows
