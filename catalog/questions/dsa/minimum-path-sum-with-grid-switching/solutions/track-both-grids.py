def min_switching_path_sum(grid1, grid2, switch_cost):
    rows = len(grid1)
    cols = len(grid1[0])
    INF = 1 << 62
    prev0 = [INF] * cols
    prev1 = [INF] * cols
    for r in range(rows):
        cur0 = [INF] * cols
        cur1 = [INF] * cols
        for c in range(cols):
            if r == 0 and c == 0:
                h0, h1 = grid1[0][0], INF
            else:
                up0 = prev0[c] if r > 0 else INF
                up1 = prev1[c] if r > 0 else INF
                left0 = cur0[c - 1] if c > 0 else INF
                left1 = cur1[c - 1] if c > 0 else INF
                h0 = min(up0, left0) + grid1[r][c]
                h1 = min(up1, left1) + grid2[r][c]
            # Switching on this cell costs switch_cost and charges nothing more.
            cur0[c] = min(h0, h1 + switch_cost)
            cur1[c] = min(h1, h0 + switch_cost)
        prev0, prev1 = cur0, cur1
    return min(prev0[-1], prev1[-1])
