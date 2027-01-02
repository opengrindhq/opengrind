def count_flips(matrix: list[list[int]]) -> int:
    # Wrong on purpose: flips the grid it is still reading, so a cell it turned into 0 triggers flips too.
    n = len(matrix)
    total = 0
    for i in range(n):
        for j in range(n):
            if matrix[i][j] == 0:
                for k in range(n):
                    if matrix[i][k] == 1:
                        matrix[i][k] = 0
                        total += 1
                    if matrix[k][j] == 1:
                        matrix[k][j] = 0
                        total += 1
    return total
