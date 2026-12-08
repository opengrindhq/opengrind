def count_flips(matrix: list[list[int]]) -> int:
    # Wrong on purpose: add the 1s of each zero row and each zero column, so a 1 on both is counted twice.
    n = len(matrix)
    total = 0
    for i in range(n):
        if 0 in matrix[i]:
            total += sum(matrix[i])
    for j in range(n):
        if any(matrix[i][j] == 0 for i in range(n)):
            total += sum(matrix[i][j] for i in range(n))
    return total
