def check_valid(matrix: list[list[int]]) -> bool:
    # Wrong on purpose: also requires the main diagonal to have no repeat.
    n = len(matrix)
    diag = set()
    for i in range(n):
        if matrix[i][i] in diag:
            return False
        diag.add(matrix[i][i])
    for i in range(n):
        if len(set(matrix[i])) != n or len(set(matrix[r][i] for r in range(n))) != n:
            return False
    return True
