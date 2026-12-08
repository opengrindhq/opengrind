def last_remaining(n):
    row = list(range(1, n + 1))
    while len(row) > 1:
        # Every pass is treated as one from the left.
        row = row[1::2]
    return row[0]
