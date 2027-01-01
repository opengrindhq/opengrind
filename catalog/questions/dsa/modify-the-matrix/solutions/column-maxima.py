def modified_matrix(matrix: list[list[int]]) -> list[list[int]]:
    m, n = len(matrix), len(matrix[0])
    # First pass: the largest value in each column. No cell is below -1.
    col_max = [-1] * n
    for i in range(m):
        for j in range(n):
            col_max[j] = max(col_max[j], matrix[i][j])
    # Second pass: each -1 takes its column's largest value.
    answer = [row[:] for row in matrix]
    for i in range(m):
        for j in range(n):
            value = matrix[i][j]
            if value == -1:
                answer[i][j] = col_max[j]
    return answer
