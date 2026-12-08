def count_flips(matrix: list[list[int]]) -> int:
    n = len(matrix)
    zero_row = [False] * n
    zero_col = [False] * n
    for i in range(n):
        for j in range(n):
            if matrix[i][j] == 0:
                zero_row[i] = True
                zero_col[j] = True
    total = 0
    for i in range(n):
        for j in range(n):
            if matrix[i][j] == 1 and (zero_row[i] or zero_col[j]):
                total += 1
    return total
