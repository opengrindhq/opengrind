def min_flips(grid):
    m, n = len(grid), len(grid[0])
    INF = float("inf")
    # cheapest[r]: fewest flips so far, when the 1s counted so far leave remainder r modulo 4.
    cheapest = [0, INF, INF, INF]
    # Each group is the cells tied together by the row and column mirrors. Visit one cell per group.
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
            # Setting the group to 0 flips its ones; setting it to 1 flips its zeros.
            choices = ((ones, 0), (zeros, 1))
            nxt = [INF] * 4
            for r in range(4):
                if cheapest[r] == INF:
                    continue
                for cost, value in choices:
                    t = (r + size * value) % 4
                    if cheapest[r] + cost < nxt[t]:
                        nxt[t] = cheapest[r] + cost
            cheapest = nxt
    return cheapest[0]
