def lucky_numbers(matrix: list[list[int]]) -> list[int]:
    m, n = len(matrix), len(matrix[0])
    result = []
    for i in range(m):
        for j in range(n):
            value = matrix[i][j]
            smallest = min(matrix[i])  # read the whole row
            largest = max(matrix[k][j] for k in range(m))  # read the whole column
            if value == smallest and value == largest:
                result.append(value)
    return result
