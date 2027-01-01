def modified_matrix(matrix: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: each -1 takes the largest value seen so far, before the column has been read to the bottom.
    m, n = len(matrix), len(matrix[0])
    col_max = [-1] * n
    answer = [row[:] for row in matrix]
    for i in range(m):
        for j in range(n):
            col_max[j] = max(col_max[j], matrix[i][j])
            if matrix[i][j] == -1:
                answer[i][j] = col_max[j]
    return answer
