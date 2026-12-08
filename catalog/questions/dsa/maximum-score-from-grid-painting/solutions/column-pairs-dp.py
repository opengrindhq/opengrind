def maximum_score(grid):
    n = len(grid)
    # prefix[c][r] is the sum of grid[0..r-1][c], the cells of column c above row r.
    prefix = [[0] * (n + 1) for _ in range(n)]
    for c in range(n):
        for r in range(n):
            prefix[c][r + 1] = prefix[c][r] + grid[r][c]
    NEG = -(1 << 62)
    # best[b][a]: the best total so far, where column c is painted to height b and column c - 1 to height a.
    # Columns before c - 1 are already scored. Heights run from 0 (nothing painted) to n (all painted).
    best = [[NEG] * (n + 1) for _ in range(n + 1)]
    for b in range(n + 1):
        best[b][0] = 0
    for c in range(n):
        pc = prefix[c]
        nxt = [[NEG] * (n + 1) for _ in range(n + 1)]
        for b in range(n + 1):
            row = best[b]
            # Column c's white cells from row b up to max(a, d) score, where a is the left height and d the
            # right height. suffix[d] covers a > d; the running maximum covers a <= d.
            suffix = [NEG] * (n + 2)
            for a in range(n, -1, -1):
                v = row[a]
                if v > NEG:
                    if a > b:
                        v += pc[a] - pc[b]
                    suffix[a] = max(suffix[a + 1], v)
                else:
                    suffix[a] = suffix[a + 1]
            run = NEG
            for d in range(n + 1):
                if row[d] > run:
                    run = row[d]
                value = NEG
                if run > NEG:
                    value = run + (pc[d] - pc[b] if d > b else 0)
                if suffix[d + 1] > value:
                    value = suffix[d + 1]
                nxt[d][b] = value
        best = nxt
    # After the last column the state's current height is the empty column past the grid, which must be 0.
    return max(0, max(best[0]))
