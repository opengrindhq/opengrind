def max_side_length(mat: list[list[int]], threshold: int) -> int:
    m, n = len(mat), len(mat[0])
    # prefix[i][j] holds the total of the cells above and to the left of (i, j), both included.
    prefix = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(m):
        for j in range(n):
            prefix[i + 1][j + 1] = mat[i][j] + prefix[i][j + 1] + prefix[i + 1][j] - prefix[i][j]

    def fits(side: int) -> bool:
        for top in range(m - side + 1):
            for left in range(n - side + 1):
                bottom, right = top + side, left + side
                total = prefix[bottom][right] - prefix[top][right] - prefix[bottom][left] + prefix[top][left]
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
