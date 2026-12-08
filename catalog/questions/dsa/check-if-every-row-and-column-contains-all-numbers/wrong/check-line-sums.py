def check_valid(matrix: list[list[int]]) -> bool:
    # Wrong on purpose: only checks that every row and column adds up to 1 + 2 + ... + n.
    n = len(matrix)
    target = n * (n + 1) // 2
    for i in range(n):
        if sum(matrix[i]) != target or sum(matrix[r][i] for r in range(n)) != target:
            return False
    return True
