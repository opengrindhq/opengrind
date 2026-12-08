def search_matrix(matrix, target):
    # Wrong on purpose: a target equal to a row's last value is treated as belonging to a later row.
    for row in matrix:
        if target < row[-1]:
            return target in row
    return False
