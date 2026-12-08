def lucky_numbers(matrix: list[list[int]]) -> list[int]:
    m, n = len(matrix), len(matrix[0])
    row_min = [min(row) for row in matrix]
    col_max = [max(matrix[i][j] for i in range(m)) for j in range(n)]
    result = []
    for i in range(m):
        for j in range(n):
            if matrix[i][j] == row_min[i] and matrix[i][j] == col_max[j]:
                result.append(matrix[i][j])
    return result
