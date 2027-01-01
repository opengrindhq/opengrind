def modified_matrix(matrix: list[list[int]]) -> list[list[int]]:
    m, n = len(matrix), len(matrix[0])
    answer = [row[:] for row in matrix]
    for i in range(m):
        for j in range(n):
            if matrix[i][j] == -1:
                # Read the whole column to find its largest value.
                largest = -1
                for r in range(m):
                    largest = max(largest, matrix[r][j])
                answer[i][j] = largest
    return answer
