def find_peak_grid(mat: list[list[int]]) -> list[int]:
    m, n = len(mat), len(mat[0])
    low, high = 0, n - 1
    while low <= high:
        mid = (low + high) // 2
        best_row = 0
        for r in range(m):
            up = mat[r - 1][mid] if r > 0 else -1
            down = mat[r + 1][mid] if r + 1 < m else -1
            if mat[r][mid] > up and mat[r][mid] > down:
                best_row = r
                break
        val = mat[best_row][mid]
        left = mat[best_row][mid - 1] if mid > 0 else -1
        right = mat[best_row][mid + 1] if mid + 1 < n else -1
        if val > left and val > right:
            return [best_row, mid]
        if left > val:
            high = mid - 1
        else:
            low = mid + 1
    return [0, 0]
