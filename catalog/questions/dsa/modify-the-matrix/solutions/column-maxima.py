def modified_matrix(matrix: list[list[int]]) -> list[list[int]]:
    m, n = len(matrix), len(matrix[0])
    col_max = [max(matrix[i][j] for i in range(m)) for j in range(n)]
    answer = [row[:] for row in matrix]
    for i in range(m):
        for j in range(n):
            if answer[i][j] == -1:
                answer[i][j] = col_max[j]
    return answer
