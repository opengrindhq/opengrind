def matrix_block_sum(mat: list[list[int]], k: int) -> list[list[int]]:
    m, n = len(mat), len(mat[0])
    answer = [[0] * n for _ in range(m)]
    for i in range(m):
        for j in range(n):
            total = 0
            for r in range(max(0, i - k), min(m - 1, i + k) + 1):
                for c in range(max(0, j - k), min(n - 1, j + k) + 1):
                    total += mat[r][c]
            answer[i][j] = total
    return answer
