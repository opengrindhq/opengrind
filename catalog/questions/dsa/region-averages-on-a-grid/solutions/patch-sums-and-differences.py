def region_averages(image: list[list[int]], threshold: int) -> list[list[int]]:
    m, n = len(image), len(image[0])
    # bad_h[r][c]: the pixels (r, c) and (r, c + 1) differ by more than the threshold.
    # bad_v[r][c]: the pixels (r, c) and (r + 1, c) differ by more than the threshold.
    bad_h = [[c + 1 < n and abs(image[r][c] - image[r][c + 1]) > threshold for c in range(n)] for r in range(m)]
    bad_v = [[r + 1 < m and abs(image[r][c] - image[r + 1][c]) > threshold for c in range(n)] for r in range(m)]
    # A patch at (i, j) is smooth when its horizontal and vertical pairs are all within the threshold.
    col_ok = [[not (bad_h[i][j] or bad_h[i + 1][j] or bad_h[i + 2][j]) for j in range(n)] for i in range(m - 2)]
    row_ok = [[not (bad_v[i][j] or bad_v[i][j + 1] or bad_v[i][j + 2]) for j in range(n - 2)] for i in range(m)]
    # Prefix sums of the image give any patch's total in constant time.
    pre = [[0] * (n + 1) for _ in range(m + 1)]
    for r in range(m):
        for c in range(n):
            pre[r + 1][c + 1] = pre[r][c + 1] + pre[r + 1][c] - pre[r][c] + image[r][c]
    # Difference arrays: adding a value to a whole 3 x 3 patch takes four corner updates.
    add_sum = [[0] * (n + 1) for _ in range(m + 1)]
    add_cnt = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(m - 2):
        for j in range(n - 2):
            if not (col_ok[i][j] and col_ok[i][j + 1] and row_ok[i][j] and row_ok[i + 1][j]):
                continue
            total = pre[i + 3][j + 3] - pre[i][j + 3] - pre[i + 3][j] + pre[i][j]
            for grid, value in ((add_sum, total // 9), (add_cnt, 1)):
                grid[i][j] += value
                grid[i][j + 3] -= value
                grid[i + 3][j] -= value
                grid[i + 3][j + 3] += value
    # Two running sums turn the corner updates into the total and the count for each pixel.
    result = [[0] * n for _ in range(m)]
    run_sum = [0] * n
    run_cnt = [0] * n
    for r in range(m):
        row_sum = row_cnt = 0
        for c in range(n):
            row_sum += add_sum[r][c]
            row_cnt += add_cnt[r][c]
            run_sum[c] += row_sum
            run_cnt[c] += row_cnt
            result[r][c] = run_sum[c] // run_cnt[c] if run_cnt[c] else image[r][c]
    return result
