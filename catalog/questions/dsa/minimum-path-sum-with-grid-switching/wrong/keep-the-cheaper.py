def min_switching_path_sum(grid1, grid2, switch_cost):
    # Wrong on purpose: keeps one total for each cell, the cheaper one, and forgets the other grid's.
    rows, cols = len(grid1), len(grid1[0])
    best = [[0] * cols for _ in range(rows)]
    side = [[1] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            if r == 0 and c == 0:
                total1 = grid1[0][0]
                total2 = total1 + switch_cost
            else:
                before = []
                if r > 0:
                    before.append((best[r - 1][c], side[r - 1][c]))
                if c > 0:
                    before.append((best[r][c - 1], side[r][c - 1]))
                into1 = min(total + (0 if grid == 1 else switch_cost) for total, grid in before)
                into2 = min(total + (0 if grid == 2 else switch_cost) for total, grid in before)
                total1 = into1 + grid1[r][c]
                total2 = into2 + grid2[r][c]
            best[r][c] = min(total1, total2)
            side[r][c] = 1 if total1 <= total2 else 2
    return best[-1][-1]
