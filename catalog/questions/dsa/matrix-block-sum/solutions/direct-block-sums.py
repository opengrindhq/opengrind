def matrix_block_sum(mat: list[list[int]], k: int) -> list[list[int]]:
    m, n = len(mat), len(mat[0])
    answer = [[0] * n for _ in range(m)]
    for i in range(m):
        r1, r2 = max(0, i - k), min(m - 1, i + k)
        for j in range(n):
            c1, c2 = max(0, j - k), min(n - 1, j + k)
            total = 0
            for r in range(r1, r2 + 1):
                for c in range(c1, c2 + 1):
                    total += mat[r][c]
            answer[i][j] = total
    return answer
