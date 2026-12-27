def max_side_length(mat: list[list[int]], threshold: int) -> int:
    m, n = len(mat), len(mat[0])
    # prefix[r][c] holds the total of every cell above row r and left of column c.
    prefix = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(m):
        for j in range(n):
            up, back, both = prefix[i][j + 1], prefix[i + 1][j], prefix[i][j]
            stored = mat[i][j] + up + back - both
            prefix[i + 1][j + 1] = stored

    def fits(side: int) -> bool:
        for top in range(m - side + 1):
            for left in range(n - side + 1):
                bottom, right = top + side, left + side
                whole, above = prefix[bottom][right], prefix[top][right]
                beside, corner = prefix[bottom][left], prefix[top][left]
                total = whole - above - beside + corner
                if total <= threshold:
                    return True
        return False

    low, high = 0, min(m, n)
    while low < high:
        mid = (low + high + 1) // 2
        if fits(mid):
            low = mid
        else:
            high = mid - 1
    return low
