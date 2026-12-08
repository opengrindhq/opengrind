def min_submatrix_sum(mat: list[list[int]], k: int) -> int:
    MOD = 10**9 + 7
    n, m = len(mat), len(mat[0])
    cells = []
    total = 0
    for i in range(n):
        row_w = (i + 1) * (n - i)
        for j in range(m):
            w = row_w * (j + 1) * (m - j)
            cells.append((w, mat[i][j]))
            total += w * mat[i][j]
    cells.sort(reverse=True)
    left = k
    for w, v in cells:
        if left == 0:
            break
        d = min(v, left)
        total -= d * w
        left -= d
    return total % MOD
