def min_flips(grid):
    m, n = len(grid), len(grid[0])
    INF = float("inf")
    # Each group is the cells tied together by the row and column mirrors. Visit one cell per group.
    groups = []
    for i in range((m + 1) // 2):
        mirror_row = m - 1 - i
        rows = {i, mirror_row}
        for j in range((n + 1) // 2):
            mirror_col = n - 1 - j
            cols = {j, mirror_col}
            cells = [grid[r][c] for r in rows for c in cols]
            size = len(cells)
            ones = sum(cells)
            zeros = size - ones
            groups.append((size, ones, zeros))

    # Fewest flips for group g and the groups after it, when the groups before it hold `total` 1s.
    def fewest(g, total):
        if g == len(groups):
            return 0 if total % 4 == 0 else INF
        size, ones, zeros = groups[g]
        best = INF
        for value in (0, 1):
            # Setting the group to 0 flips its ones; setting it to 1 flips its zeros.
            cost = ones if value == 0 else zeros
            with_group = total + size * value
            after = fewest(g + 1, with_group)
            flips = cost + after
            best = min(best, flips)
        return best

    return fewest(0, 0)
