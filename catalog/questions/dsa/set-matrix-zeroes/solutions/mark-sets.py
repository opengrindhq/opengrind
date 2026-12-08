def set_zeroes(matrix):
    rows = {i for i, row in enumerate(matrix) for value in row if value == 0}
    cols = {j for row in matrix for j, value in enumerate(row) if value == 0}
    for i, row in enumerate(matrix):
        for j in range(len(row)):
            if i in rows or j in cols:
                row[j] = 0
