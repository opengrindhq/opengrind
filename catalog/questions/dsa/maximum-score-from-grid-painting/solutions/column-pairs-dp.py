from itertools import accumulate


def maximum_score(grid):
    n = len(grid)
    NEG = float("-inf")
    # best[b][a]: the best total so far, where column c is painted to height b and column c - 1 to height a.
    # Columns before c - 1 are already scored. Heights run from 0 (nothing painted) to n (all painted).
    best = [[0] + [NEG] * n for _ in range(n + 1)]
    for c in range(n):
        # prefix[r] is the sum of grid[0..r-1][c], the cells of column c above row r.
        prefix = [0] + list(accumulate(grid[r][c] for r in range(n)))
        nxt = [[0] * (n + 1) for _ in range(n + 1)]
        for b in range(n + 1):
            row = best[b]
            # gain[h]: what column c scores when its taller neighbour has height h, its white cells from row b to h - 1.
            gain = [max(0, total - prefix[b]) for total in prefix]
            # shorter[d]: the best total before column c over left heights a <= d. The right height d decides the gain.
            shorter = list(accumulate(row, max))
            # taller[d + 1]: the best total with column c, over left heights a > d. The left height decides the gain.
            taller = [NEG] * (n + 2)
            for a in range(n, -1, -1):
                taller[a] = max(taller[a + 1], row[a] + gain[a])
            for d in range(n + 1):
                nxt[d][b] = max(shorter[d] + gain[d], taller[d + 1])
        best = nxt
    # The empty column past the grid can't be painted, so only next height 0 counts.
    return max(best[0])
