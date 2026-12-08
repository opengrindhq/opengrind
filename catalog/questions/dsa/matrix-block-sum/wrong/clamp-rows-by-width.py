def matrix_block_sum(mat: list[list[int]], k: int) -> list[list[int]]:
    # Wrong on purpose: the bottom row limit uses the number of columns instead of rows.
    m, n = len(mat), len(mat[0])
    table = [[0] * (n + 1) for _ in range(m + 1)]
    for r in range(m):
        for c in range(n):
            table[r + 1][c + 1] = mat[r][c] + table[r][c + 1] + table[r + 1][c] - table[r][c]
    answer = [[0] * n for _ in range(m)]
    for i in range(m):
        r1, r2 = max(0, i - k), min(n - 1, i + k)
        for j in range(n):
            c1, c2 = max(0, j - k), min(n - 1, j + k)
            answer[i][j] = (table[r2 + 1][c2 + 1] - table[r1][c2 + 1]
                            - table[r2 + 1][c1] + table[r1][c1])
    return answer
