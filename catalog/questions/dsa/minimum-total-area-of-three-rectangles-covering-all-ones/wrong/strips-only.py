def minimum_sum(grid):
    # Wrong on purpose: only three full-height strips or three full-width strips.
    R, C = len(grid), len(grid[0])
    def box(r1, r2, c1, c2):
        cells = [(r, c) for r in range(r1, r2) for c in range(c1, c2) if grid[r][c]]
        if not cells:
            return 0
        rs = [p[0] for p in cells]; cs = [p[1] for p in cells]
        return (max(rs) - min(rs) + 1) * (max(cs) - min(cs) + 1)
    best = box(0, R, 0, C) * 3
    for a in range(1, R):
        for b in range(a + 1, R):
            best = min(best, box(0, a, 0, C) + box(a, b, 0, C) + box(b, R, 0, C))
    for a in range(1, C):
        for b in range(a + 1, C):
            best = min(best, box(0, R, 0, a) + box(0, R, a, b) + box(0, R, b, C))
    return best
