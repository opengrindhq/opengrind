def min_submatrix_sum(mat: list[list[int]], k: int) -> int:
    # Wrong on purpose: spend decrements on the largest cell values, ignoring where the cells sit.
    MOD = 10**9 + 7
    n, m = len(mat), len(mat[0])
    cells = []
    total = 0
    for i in range(n):
        for j in range(m):
            w = (i + 1) * (n - i) * (j + 1) * (m - j)
            total += w * mat[i][j]
            cells.append((mat[i][j], w))
    cells.sort(reverse=True)
    left = k
    for v, w in cells:
        if left == 0:
            break
        d = min(v, left)
        total -= d * w
        left -= d
    return total % MOD
