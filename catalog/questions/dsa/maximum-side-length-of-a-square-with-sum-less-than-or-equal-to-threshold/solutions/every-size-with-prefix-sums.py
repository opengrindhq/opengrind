def max_side_length(mat: list[list[int]], threshold: int) -> int:
    m, n = len(mat), len(mat[0])
    prefix = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(m):
        for j in range(n):
            prefix[i + 1][j + 1] = mat[i][j] + prefix[i][j + 1] + prefix[i + 1][j] - prefix[i][j]
    for side in range(min(m, n), 0, -1):
        for top in range(m - side + 1):
            for left in range(n - side + 1):
                bottom, right = top + side, left + side
                total = prefix[bottom][right] - prefix[top][right] - prefix[bottom][left] + prefix[top][left]
                if total <= threshold:
                    return side
    return 0
