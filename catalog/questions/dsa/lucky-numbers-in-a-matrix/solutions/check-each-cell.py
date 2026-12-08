def lucky_numbers(matrix: list[list[int]]) -> list[int]:
    m, n = len(matrix), len(matrix[0])
    result = []
    for i in range(m):
        for j in range(n):
            value = matrix[i][j]
            if value == min(matrix[i]) and value == max(matrix[k][j] for k in range(m)):
                result.append(value)
    return result
