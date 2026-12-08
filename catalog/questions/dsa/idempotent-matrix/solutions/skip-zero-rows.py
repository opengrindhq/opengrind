def is_idempotent(matrix: list[list[int]]) -> bool:
    n = len(matrix)
    for i in range(n):
        row = [0] * n
        for k in range(n):
            a = matrix[i][k]
            if a != 0:
                other = matrix[k]
                for j in range(n):
                    row[j] += a * other[j]
        if row != matrix[i]:
            return False
    return True
