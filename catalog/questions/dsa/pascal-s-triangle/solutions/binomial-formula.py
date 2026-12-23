from math import comb


def generate(num_rows):
    rows = []
    for i in range(num_rows):
        row = []
        for j in range(i + 1):
            ways = comb(i, j)  # the ways to choose j items from i
            row.append(ways)
        rows.append(row)
    return rows
