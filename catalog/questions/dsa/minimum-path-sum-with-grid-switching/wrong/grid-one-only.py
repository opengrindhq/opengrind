def min_switching_path_sum(grid1, grid2, switch_cost):
    # Wrong on purpose: never switches grids, so grid2 and switch_cost are ignored.
    rows = len(grid1)
    cols = len(grid1[0])
    best = [[0] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            if r == 0 and c == 0:
                best[r][c] = grid1[0][0]
            else:
                options = []
                if r > 0:
                    options.append(best[r - 1][c])
                if c > 0:
                    options.append(best[r][c - 1])
                best[r][c] = min(options) + grid1[r][c]
    return best[-1][-1]
