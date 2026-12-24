def matrix_block_sum(mat: list[list[int]], k: int) -> list[list[int]]:
    m, n = len(mat), len(mat[0])
    row_totals = [[0] * (n + 1) for _ in range(m)]
    for r in range(m):
        for c in range(n):
            row_totals[r][c + 1] = row_totals[r][c] + mat[r][c]
    answer = [[0] * n for _ in range(m)]
    for i in range(m):
        r1, r2 = max(0, i - k), min(m - 1, i + k)
        for j in range(n):
            c1, c2 = max(0, j - k), min(n - 1, j + k)
            parts = [row_totals[r][c2 + 1] - row_totals[r][c1] for r in range(r1, r2 + 1)]
            total = sum(parts)
            answer[i][j] = total
    return answer
