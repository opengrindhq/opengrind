def diagonal_gap(grid: list[list[int]]) -> list[list[int]]:
    m, n = len(grid), len(grid[0])
    answer = [[0] * n for _ in range(m)]
    starts = [(0, c) for c in range(n)] + [(r, 0) for r in range(1, m)]
    for r0, c0 in starts:
        cells = []
        r, c = r0, c0
        while r < m and c < n:
            cells.append((r, c))
            r += 1
            c += 1
        # above[k]: distinct values before cell k on this diagonal. below[k]: distinct values after it.
        above, seen = [], set()
        for r, c in cells:
            above.append(len(seen))
            seen.add(grid[r][c])
        below, seen = [0] * len(cells), set()
        for k in range(len(cells) - 1, -1, -1):
            r, c = cells[k]
            below[k] = len(seen)
            seen.add(grid[r][c])
        for k, (r, c) in enumerate(cells):
            answer[r][c] = abs(above[k] - below[k])
    return answer
