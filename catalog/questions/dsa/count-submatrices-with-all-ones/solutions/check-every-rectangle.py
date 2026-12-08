def num_submat(mat: list[list[int]]) -> int:
    m, n = len(mat), len(mat[0])
    # ones[i][j]: how many 1s lie above row i and left of column j.
    ones = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(m):
        for j in range(n):
            ones[i + 1][j + 1] = mat[i][j] + ones[i][j + 1] + ones[i + 1][j] - ones[i][j]
    total = 0
    for top in range(m):
        for bottom in range(top + 1, m + 1):
            for left in range(n):
                for right in range(left + 1, n + 1):
                    area = (bottom - top) * (right - left)
                    inside = ones[bottom][right] - ones[top][right] - ones[bottom][left] + ones[top][left]
                    if inside == area:
                        total += 1
    return total
