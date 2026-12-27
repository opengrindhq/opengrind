def matrix_rank_transform(matrix: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: gives each cell its own rank in sorted order, so equal cells in one row or column
    # get different ranks.
    m, n = len(matrix), len(matrix[0])
    row_last = [0] * m
    col_last = [0] * n
    answer = [[0] * n for _ in range(m)]
    for value, r, c in sorted((matrix[r][c], r, c) for r in range(m) for c in range(n)):
        row_bar, col_bar = row_last[r], col_last[c]
        bar = max(row_bar, col_bar)
        rank = bar + 1
        answer[r][c] = rank
        row_last[r] = rank
        col_last[c] = rank
    return answer
