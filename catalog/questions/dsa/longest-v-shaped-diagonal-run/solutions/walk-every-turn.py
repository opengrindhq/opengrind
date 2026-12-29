# Directions in clockwise order on the screen: down-right, down-left, up-left, up-right.
D = [(1, 1), (1, -1), (-1, -1), (-1, 1)]
# AFTER[v] is the value that must come right after v on a run.
AFTER = [2, 2, 0]


def len_of_v_diagonal(grid):
    n, m = len(grid), len(grid[0])
    # Whether the pattern goes on from (r, c) to the cell at (r + dr, c + dc).
    fits = lambda r, c, dr, dc: 0 <= r + dr < n and 0 <= c + dc < m and grid[r + dr][c + dc] == AFTER[grid[r][c]]

    # The cells of one leg: from (r, c) in one direction, for as long as the pattern holds.
    def walk(r, c, way):
        dr, dc = D[way]
        cells = [(r, c)]
        while fits(r, c, dr, dc):
            r, c = r + dr, c + dc
            cells.append((r, c))
        return cells

    best = 0
    for i in range(n):
        for j in [j for j in range(m) if grid[i][j] == 1]:
            for k in range(4):
                k2 = (k + 1) % 4
                first = walk(i, j, k)
                # Turn after 1 cell, after 2 cells, and so on, up to the end of the first leg.
                for size in range(1, len(first) + 1):
                    before = first[:size]
                    after = walk(*before[-1], k2)[1:]
                    total = len(before) + len(after)
                    best = max(best, total)
    return best
