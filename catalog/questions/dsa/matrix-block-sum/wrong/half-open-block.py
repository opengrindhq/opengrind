def matrix_block_sum(mat: list[list[int]], k: int) -> list[list[int]]:
    # Wrong on purpose: the bottom and right ends of each block stop one short.
    m, n = len(mat), len(mat[0])
    answer = [[0] * n for _ in range(m)]
    for i in range(m):
        for j in range(n):
            total = 0
            for r in range(max(0, i - k), min(m, i + k)):
                for c in range(max(0, j - k), min(n, j + k)):
                    total += mat[r][c]
            answer[i][j] = total
    return answer
