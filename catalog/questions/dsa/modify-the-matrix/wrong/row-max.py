def modified_matrix(matrix: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: each -1 takes the largest value in its row.
    answer = [row[:] for row in matrix]
    for i, row in enumerate(matrix):
        row_max = max(row)
        for j in range(len(row)):
            if answer[i][j] == -1:
                answer[i][j] = row_max
    return answer
