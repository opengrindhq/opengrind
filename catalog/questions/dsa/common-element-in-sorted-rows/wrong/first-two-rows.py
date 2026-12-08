def common_element(matrix: list[list[int]]) -> int:
    # Wrong on purpose: only compares the first row with the second.
    if len(matrix) == 1:
        return matrix[0][0]
    for value in matrix[0]:
        if value in matrix[1]:
            return value
    return -1
