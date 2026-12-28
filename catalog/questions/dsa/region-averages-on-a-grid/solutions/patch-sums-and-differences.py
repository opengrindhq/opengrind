def region_averages(image: list[list[int]], threshold: int) -> list[list[int]]:
    m, n = len(image), len(image[0])
    # bad_h[r][c]: the pixels (r, c) and (r, c + 1) differ by more than the threshold.
    # bad_v[r][c]: the pixels (r, c) and (r + 1, c) differ by more than the threshold.
    bad_h = [[c + 1 < n and abs(image[r][c] - image[r][c + 1]) > threshold for c in range(n)] for r in range(m)]
    bad_v = [[r + 1 < m and abs(image[r][c] - image[r + 1][c]) > threshold for c in range(n)] for r in range(m)]
    # col_ok[i][j]: the side-by-side pairs between columns j and j + 1, rows i to i + 2, are all within the threshold.
    # row_ok[i][j]: the pairs between rows i and i + 1, columns j to j + 2, are all within the threshold.
    col_ok = [[not (bad_h[i][j] or bad_h[i + 1][j] or bad_h[i + 2][j]) for j in range(n)] for i in range(m - 2)]
    row_ok = [[not (bad_v[i][j] or bad_v[i][j + 1] or bad_v[i][j + 2]) for j in range(n - 2)] for i in range(m)]
    # Prefix sums: pre[r][c] is the sum of every pixel above row r and left of column c.
    pre = [[0] * (n + 1) for _ in range(m + 1)]
    for r in range(m):
        for c in range(n):
            pre[r + 1][c + 1] = pre[r][c + 1] + pre[r + 1][c] - pre[r][c] + image[r][c]
    # Difference arrays: adding a value to a whole 3 x 3 patch takes four marks, so there is a spare row and column.
    add_sum = [[0] * (n + 1) for _ in range(m + 1)]
    add_cnt = [[0] * (n + 1) for _ in range(m + 1)]
    for i in range(m - 2):
        for j in range(n - 2):
            smooth = col_ok[i][j] and col_ok[i][j + 1] and row_ok[i][j] and row_ok[i + 1][j]
            if not smooth:
                continue
            whole, above, left, corner = pre[i + 3][j + 3], pre[i][j + 3], pre[i + 3][j], pre[i][j]
            total = whole - above - left + corner
            level = total // 9
            add_sum[i][j] += level
            add_sum[i][j + 3] -= level
            add_sum[i + 3][j] -= level
            add_sum[i + 3][j + 3] += level
            add_cnt[i][j] += 1
            add_cnt[i][j + 3] -= 1
            add_cnt[i + 3][j] -= 1
            add_cnt[i + 3][j + 3] += 1
    # A pixel's total is the total of the pixel above it, plus the marks so far in its own row. Counts work the same way.
    result = []
    run_sum = [0] * n
    run_cnt = [0] * n
    for r in range(m):
        row_sum = row_cnt = 0
        for c in range(n):
            row_sum, row_cnt = row_sum + add_sum[r][c], row_cnt + add_cnt[r][c]
            run_sum[c] += row_sum
            run_cnt[c] += row_cnt
        # A pixel in no smooth patch has a count of 0 and keeps its own intensity.
        result.append([run_sum[c] // run_cnt[c] if run_cnt[c] else image[r][c] for c in range(n)])
    return result
