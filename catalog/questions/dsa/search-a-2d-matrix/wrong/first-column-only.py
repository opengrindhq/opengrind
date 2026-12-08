def search_matrix(matrix, target):
    # Wrong on purpose: only the first value of each row is ever compared with the target.
    return any(row[0] == target for row in matrix)
