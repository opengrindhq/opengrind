def min_switching_path_sum(grid1, grid2, switch_cost):
    rows, cols = len(grid1), len(grid1[0])
    INF = 10**9  # more than any path can cost
    # The cheapest totals for the row above, standing in grid 1 and in grid 2.
    above1 = [INF] * cols
    above2 = [INF] * cols
    for r in range(rows):
        best1 = [INF] * cols
        best2 = [INF] * cols
        for c in range(cols):
            if r == 0 and c == 0:
                arrive1, arrive2 = grid1[0][0], INF  # the path starts in grid 1
            else:
                up1, up2 = above1[c], above2[c]
                left1 = best1[c - 1] if c > 0 else INF
                left2 = best2[c - 1] if c > 0 else INF
                before1 = min(up1, left1)
                before2 = min(up2, left2)
                arrive1 = before1 + grid1[r][c]
                arrive2 = before2 + grid2[r][c]
            # Switching on this cell costs switch_cost and charges nothing more.
            switch1 = arrive2 + switch_cost
            switch2 = arrive1 + switch_cost
            best1[c] = min(arrive1, switch1)
            best2[c] = min(arrive2, switch2)
        above1, above2 = best1, best2
    return min(above1[-1], above2[-1])
